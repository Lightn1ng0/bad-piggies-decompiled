using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildWindowsAssetBundles
{
    private const string OutputPath = "Assets/StreamingAssets/AssetBundles";

    [MenuItem("Tools/AssetBundles/Build Windows (Incremental)")]
    public static void BuildIncremental()
    {
        Build(BuildAssetBundleOptions.None);
    }

    [MenuItem("Tools/AssetBundles/Build Windows (Force Rebuild)")]
    public static void BuildForceRebuild()
    {
        Build(BuildAssetBundleOptions.ForceRebuildAssetBundle);
    }

    private static void Build(BuildAssetBundleOptions options)
    {
        if (!Directory.Exists(OutputPath))
        {
            Directory.CreateDirectory(OutputPath);
        }

        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
            OutputPath,
            options,
            BuildTarget.StandaloneWindows64
        );

        if (manifest == null)
        {
            Debug.LogError($"Failed to build AssetBundles at '{OutputPath}'. Check the Console for details.");
            return;
        }

        string[] builtBundles = manifest.GetAllAssetBundles();
        int renamedCount = 0;

        foreach (string bundleName in builtBundles)
        {
            string sourceFile = Path.Combine(OutputPath, bundleName);
            if (!File.Exists(sourceFile))
            {
                continue;
            }

            string formattedName = FormatUnderscoreName(bundleName);
            string targetFileName = formattedName.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase)
                ? formattedName
                : formattedName + ".unity3d";

            string destFile = Path.Combine(OutputPath, targetFileName);

            if (File.Exists(destFile))
            {
                File.Delete(destFile);
            }

            File.Move(sourceFile, destFile);
            renamedCount++;
        }

        AssetDatabase.Refresh();
        Debug.Log($"Built and formatted {renamedCount} AssetBundle(s) for StandaloneWindows64 at '{OutputPath}'.");
    }

    private static string FormatUnderscoreName(string rawName)
    {
        string noExt = rawName.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase)
            ? rawName[..^".unity3d".Length]
            : rawName;

        string[] parts = noExt.Split('_');
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
            {
                parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i].Substring(1);
            }
        }

        return string.Join("_", parts);
    }
}