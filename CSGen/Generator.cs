using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CSGen;

[Generator(LanguageNames.CSharp)]
public sealed class Generator : IIncrementalGenerator {
    private static readonly DiagnosticDescriptor MissingStructsFile = new(
        "CSG001",
        "Missing structs YAML file",
        "Could not find structs YAML file: {0}. Set <CSGen_StructsFile> in your .csproj (and add it to <CompilerVisibleProperty Include=\"CSGen_StructsFile\" />) or include ffxiv_structs.yml as <AdditionalFiles>.",
        "CSGen",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor MissingRequestsFile = new(
        "CSG002",
        "Missing requests file",
        "No requests file found. Add ClientStructs.txt / CSGen.txt as <AdditionalFiles> or set <CSGen_RequestsFile> (with <CompilerVisibleProperty Include=\"CSGen_RequestsFile\" />).",
        "CSGen",
        DiagnosticSeverity.Info,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor UnresolvedRequest = new(
        "CSG003",
        "Unresolved CSGen request",
        "{0} (line {1})",
        "CSGen",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor GenerationError = new(
        "CSG004",
        "CSGen generation error",
        "Failed to generate code: {0}",
        "CSGen",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly object CacheLock = new();
    private static string? _cachedPath;
    private static DateTime _cachedWriteTime;
    private static StructDatabase? _cachedDb;

    public void Initialize(IncrementalGeneratorInitializationContext context) {
        var inputs = context.AnalyzerConfigOptionsProvider
            .Combine(context.AdditionalTextsProvider.Collect());

        context.RegisterSourceOutput(inputs, static (spc, pair) => Execute(spc, pair.Left, pair.Right));
    }

    private static void Execute(
        SourceProductionContext spc,
        AnalyzerConfigOptionsProvider optionsProvider,
        ImmutableArray<AdditionalText> additionalTexts) {

        try {
            var global = optionsProvider.GlobalOptions;
            var projectDir = GetOption(global, "build_property.MSBuildProjectDirectory")
                ?? GetOption(global, "build_property.ProjectDir")
                ?? "";

            var structsPathOpt = GetOption(global, "build_property.CSGen_StructsFile")
                ?? GetOption(global, "build_property.CSGenStructsFile")
                ?? GetOption(global, "build_property.StructsFile");

            var requestsPathOpt = GetOption(global, "build_property.CSGen_RequestsFile")
                ?? GetOption(global, "build_property.CSGenRequestsFile")
                ?? GetOption(global, "build_property.RequestsFile");

            var rootNs = GetOption(global, "build_property.CSGen_RootNamespace")
                ?? GetOption(global, "build_property.CSGenRootNamespace")
                ?? "FFXIVClientStructs";

            var includeFuncsStr = GetOption(global, "build_property.CSGen_IncludeFunctions")
                ?? GetOption(global, "build_property.CSGenIncludeFunctions")
                ?? "true";
            bool includeAllFunctionsOnRequestedStructs = !string.Equals(includeFuncsStr, "false", StringComparison.OrdinalIgnoreCase);

            var followPointersStr = GetOption(global, "build_property.CSGen_FollowPointers")
                ?? GetOption(global, "build_property.CSGenFollowPointers")
                ?? "false";
            bool followPointers = string.Equals(followPointersStr, "true", StringComparison.OrdinalIgnoreCase);

            // 1. Load requests file (AdditionalFiles first, then disk via CSGen_RequestsFile)
            var requestContents = new List<string>();
            if (!string.IsNullOrWhiteSpace(requestsPathOpt)) {
                var resolvedReq = ResolvePath(projectDir, requestsPathOpt!);
                var addMatch = additionalTexts.FirstOrDefault(a =>
                    string.Equals(Path.GetFullPath(a.Path), resolvedReq, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Path.GetFileName(a.Path), Path.GetFileName(resolvedReq), StringComparison.OrdinalIgnoreCase));
                if (addMatch != null) {
                    var txt = addMatch.GetText(spc.CancellationToken)?.ToString();
                    if (txt != null) requestContents.Add(txt);
                } else if (ReadFileIfExists(resolvedReq, out var diskTxt)) {
                    requestContents.Add(diskTxt);
                }
            }

            if (requestContents.Count == 0) {
                foreach (var add in additionalTexts) {
                    var fileName = Path.GetFileName(add.Path);
                    if (string.Equals(fileName, "ClientStructs.txt", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(fileName, "CSGen.txt", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(fileName, "FFXIVClientStructs.txt", StringComparison.OrdinalIgnoreCase)) {
                        var txt = add.GetText(spc.CancellationToken)?.ToString();
                        if (txt != null) requestContents.Add(txt);
                    }
                }
            }

            if (requestContents.Count == 0 && !string.IsNullOrEmpty(projectDir)) {
                foreach (var candidate in new[] { "ClientStructs.txt", "CSGen.txt", "FFXIVClientStructs.txt" }) {
                    var diskPath = Path.Combine(projectDir, candidate);
                    if (ReadFileIfExists(diskPath, out var diskTxt)) {
                        requestContents.Add(diskTxt);
                        break;
                    }
                }
            }

            if (requestContents.Count == 0) {
                spc.ReportDiagnostic(Diagnostic.Create(MissingRequestsFile, Location.None));
                return;
            }

            var entries = new List<RequestEntry>();
            foreach (var rc in requestContents) {
                entries.AddRange(RequestParser.ParseLines(rc));
            }
            if (entries.Count == 0)
                return;

            // 2. Load structs YAML (AdditionalFiles or disk via CSGen_StructsFile)
            StructDatabase? db = null;
            string? checkedPath = null;

            if (!string.IsNullOrWhiteSpace(structsPathOpt)) {
                var resolvedStructs = ResolvePath(projectDir, structsPathOpt!);
                checkedPath = resolvedStructs;
                var addMatch = additionalTexts.FirstOrDefault(a =>
                    string.Equals(Path.GetFullPath(a.Path), resolvedStructs, StringComparison.OrdinalIgnoreCase));
                if (addMatch != null) {
                    var yamlText = addMatch.GetText(spc.CancellationToken)?.ToString();
                    if (yamlText != null)
                        db = YamlParser.Parse(yamlText);
                } else {
                    db = LoadDatabaseFromDisk(resolvedStructs);
                }
            } else {
                var addMatch = additionalTexts.FirstOrDefault(a =>
                    string.Equals(Path.GetFileName(a.Path), "ffxiv_structs.yml", StringComparison.OrdinalIgnoreCase));
                if (addMatch != null) {
                    checkedPath = addMatch.Path;
                    var yamlText = addMatch.GetText(spc.CancellationToken)?.ToString();
                    if (yamlText != null)
                        db = YamlParser.Parse(yamlText);
                } else if (!string.IsNullOrEmpty(projectDir)) {
                    var fallback = Path.Combine(projectDir, "ffxiv_structs.yml");
                    checkedPath = fallback;
                    db = LoadDatabaseFromDisk(fallback);
                }
            }

            if (db == null) {
                spc.ReportDiagnostic(Diagnostic.Create(MissingStructsFile, Location.None, checkedPath ?? "(not specified)"));
                return;
            }

            // 3. Resolve requests -> transitive closure -> emit C#
            var resolved = RequestParser.Resolve(db, entries);
            foreach (var (lineNum, msg, _) in resolved.Diagnostics) {
                spc.ReportDiagnostic(Diagnostic.Create(UnresolvedRequest, Location.None, msg, lineNum));
            }

            var resolver = new TypeResolver(db, rootNs);
            var closure = resolver.ComputeClosure(resolved, includeAllFunctionsOnRequestedStructs, followPointers);
            var emitter = new CodeEmitter(db, resolver, rootNs);
            var files = emitter.Emit(closure);

            foreach (var (hintName, source) in files) {
                spc.AddSource(hintName, source);
            }
        } catch (Exception ex) {
            spc.ReportDiagnostic(Diagnostic.Create(GenerationError, Location.None, ex.ToString()));
        }
    }

    private static string? GetOption(AnalyzerConfigOptions options, string key) {
        return options.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val) ? val.Trim() : null;
    }

    private static string ResolvePath(string projectDir, string path) {
        if (Path.IsPathRooted(path) || string.IsNullOrEmpty(projectDir))
            return Path.GetFullPath(path);
        return Path.GetFullPath(Path.Combine(projectDir, path));
    }

#pragma warning disable RS1035 // File IO is required when reading paths specified via CompilerVisibleProperty
    private static bool ReadFileIfExists(string path, out string content) {
        if (File.Exists(path)) {
            content = File.ReadAllText(path);
            return true;
        }
        content = "";
        return false;
    }

    private static StructDatabase? LoadDatabaseFromDisk(string path) {
        if (!File.Exists(path))
            return null;

        var writeTime = File.GetLastWriteTimeUtc(path);
        lock (CacheLock) {
            if (_cachedDb != null &&
                string.Equals(_cachedPath, path, StringComparison.OrdinalIgnoreCase) &&
                _cachedWriteTime == writeTime) {
                return _cachedDb;
            }
        }

        var text = File.ReadAllText(path);
        var db = YamlParser.Parse(text);

        lock (CacheLock) {
            _cachedPath = path;
            _cachedWriteTime = writeTime;
            _cachedDb = db;
        }

        return db;
    }
#pragma warning restore RS1035
}
