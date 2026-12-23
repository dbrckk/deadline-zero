using System;
using UnityEditor;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    /// <summary>
    /// Migration acceptance probes. These are editor batchmode validators, not NUnit tests
    /// (repository policy forbids adding new unit test files).
    /// </summary>
    public static class DzMigrationProbes
    {
        static void Pass(string message) { Debug.Log("DZ_PROBE_OK " + message); }
        static void Fail(string message) { Debug.LogError("DZ_PROBE_FAIL " + message); EditorApplication.Exit(1); }

        public static void ImportProbe()
        {
            var models = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art/Converted" }).Length;
            var textures = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/Art/Textures" }).Length;
            var clips = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio/Authored" }).Length;
            if (models != 83 || textures < 48 || clips != 37)
                Fail($"models={models} textures={textures} clips={clips}");
            Pass($"models={models} textures={textures} audio={clips}");
        }
    }
}
