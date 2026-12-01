using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;
using MeowSci.KsaAbstractions.Persistence;

namespace MeowSci.CameraControllerOverrideLib.Persistence;

/// <summary>
/// Global, cross-save library of reusable cutscenes: one JSON file per cutscene under
/// <c>.unscience/camera-cutscenes/</c>. Independent of scene saves, so a cutscene authored on one
/// vehicle can be loaded onto any other vehicle in any save. Files written by another
/// <see cref="Cutscene.CurrentVersion"/> are ignored (not listed, not loaded, not deleted).
/// </summary>
public sealed class CutsceneLibrary
{
    public const string FolderName = "camera-cutscenes";
    private const string Extension = ".json";
    private const long MaxFileBytes = 4 * 1024 * 1024;

    public CutsceneLibrary(string? dataRoot = null)
        => DirectoryPath = Path.Combine(dataRoot ?? KsaPaths.ModDataDir, FolderName);

    public string DirectoryPath { get; }

    /// <summary>Saved cutscene names of the current data version, alphabetical.</summary>
    public IReadOnlyList<string> List()
    {
        try
        {
            if (!Directory.Exists(DirectoryPath)) return Array.Empty<string>();
            return Directory.EnumerateFiles(DirectoryPath, "*" + Extension)
                .Select(Path.GetFileNameWithoutExtension).OfType<string>()
                .Where(n => !n.StartsWith('.') && ReadFileVersion(Path.Combine(DirectoryPath, n + Extension)) == Cutscene.CurrentVersion)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"camera-controller-override: library scan failed: {ex.Message}");
            return Array.Empty<string>();
        }
    }

    public bool Exists(string name) => TryFileName(name, out var file, out _) && File.Exists(file);

    /// <summary>Write <paramref name="cutscene"/> under its name. Returns an error message or null.</summary>
    public string? Save(Cutscene cutscene)
    {
        try
        {
            CutsceneValidator.Require(cutscene);
            if (!TryFileName(cutscene.Name, out var file, out var error)) return error;
            Directory.CreateDirectory(DirectoryPath);
            string json = JsonSerializer.Serialize(cutscene, SaveJson.Options);
            string temp = file + ".tmp";
            File.WriteAllText(temp, json);
            File.Move(temp, file, overwrite: true);
            return null;
        }
        catch (Exception ex)
        {
            return $"Save failed: {ex.Message}";
        }
    }

    /// <summary>Load and validate a cutscene. Returns null and sets <paramref name="error"/> on failure.</summary>
    public Cutscene? Load(string name, out string? error)
    {
        try
        {
            if (!TryFileName(name, out var file, out error)) return null;
            if (!File.Exists(file)) { error = "Not found."; return null; }
            if (new FileInfo(file).Length > MaxFileBytes) { error = "File is too large."; return null; }
            int? version = ReadFileVersion(file);
            if (version != Cutscene.CurrentVersion)
            {
                error = $"Saved by data version {version?.ToString() ?? "unknown"} (current {Cutscene.CurrentVersion}); ignored.";
                return null;
            }
            var cutscene = JsonSerializer.Deserialize<Cutscene>(File.ReadAllText(file), SaveJson.Options)
                ?? throw new InvalidOperationException("Empty file.");
            CutsceneValidator.Require(cutscene);
            cutscene.Name = name;
            return cutscene;
        }
        catch (Exception ex)
        {
            error = $"Load failed: {ex.Message}";
            return null;
        }
    }

    /// <summary>Top-level <c>Version</c> of a library file, or null when unreadable/absent.</summary>
    private static int? ReadFileVersion(string file)
    {
        try
        {
            if (new FileInfo(file).Length > MaxFileBytes) return null;
            using var document = JsonDocument.Parse(File.ReadAllText(file));
            var root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty(nameof(Cutscene.Version), out var v)
                && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int version) ? version : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public string? Delete(string name)
    {
        try
        {
            if (!TryFileName(name, out var file, out var error)) return error;
            if (File.Exists(file)) File.Delete(file);
            return null;
        }
        catch (Exception ex)
        {
            return $"Delete failed: {ex.Message}";
        }
    }

    /// <summary>Names become file names: reject path separators and invalid characters rather than rewriting them.</summary>
    private bool TryFileName(string name, out string file, out string? error)
    {
        file = "";
        error = null;
        string trimmed = name?.Trim() ?? "";
        if (trimmed.Length == 0) { error = "Name is required."; return false; }
        if (trimmed.Length > CutsceneValidator.MaxNameLength) { error = $"Name is limited to {CutsceneValidator.MaxNameLength} characters."; return false; }
        if (trimmed != name || trimmed.StartsWith('.') || trimmed.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || trimmed.IndexOfAny(new[] { '/', '\\', ':' }) >= 0)
        { error = "Name contains characters that cannot be used in a file name."; return false; }
        file = Path.Combine(DirectoryPath, trimmed + Extension);
        return true;
    }
}
