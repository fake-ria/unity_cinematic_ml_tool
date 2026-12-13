using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;


public partial class CinematicToolWindow
{
    private const int RecommendedExamples = 500;
    private readonly Dictionary<int, int> exampleCounts = new Dictionary<int, int>();

    // OUTSIDE Assets/, so Unity never imports thousands of JSON files.
    private static string TrainingRoot =>
        Path.Combine(Directory.GetParent(Application.dataPath).FullName,
                     "CinematicTrainingData");

    partial void DrawTrainingPanel()
    {
        EditorGUILayout.LabelField("Training", EditorStyles.boldLabel);
        int count = CountTrainingExamples(selectedShot);

        using (new EditorGUILayout.HorizontalScope())
        {
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.3f, 0.85f, 0.3f);
            if (GUILayout.Button("Confirm + Log")) LogCurrentPlacement();
            GUI.backgroundColor = prev;
            GUILayout.Label($"{count} logged", GUILayout.Width(90));
        }

        if (count < RecommendedExamples)
            EditorGUILayout.HelpBox(
                $"Log at least {RecommendedExamples} examples for this shot before training. "
              + $"Current: {count}.", MessageType.Info);
    }

    internal void LogCurrentPlacement()
    {
        if (selectedSubject == null || selectedShot == null || activeCamera == null)
        {
            ShowNotification(new GUIContent("Select a character and a shot first."));
            return;
        }

        Transform subject = selectedSubject.transform;
        CameraTransform ruleBased = ComputeRuleBasedPlacement(selectedShot, subject);

        var example = new TrainingExample
        {
            shotName = selectedShot.shotName,
            shotId = selectedShot.shotId,
            input = CinematicFeatures.EncodeInput(subject, selectedShot.shotId,
                                                  ruleBased, GetEyeHeight(subject)),
            target = CinematicFeatures.EncodeTarget(subject, ruleBased, currentPlacement),
            timestampUtc = DateTime.UtcNow.ToString("o")
        };

        string dir = ShotFolder(selectedShot);
        Directory.CreateDirectory(dir);
        string file = Path.Combine(dir,
            $"{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.json");
        File.WriteAllText(file, JsonUtility.ToJson(example, true));

        exampleCounts.Remove(selectedShot.shotId);
        ShowNotification(new GUIContent("Logged " + selectedShot.shotName));
        Repaint();
    }
    partial void LogPlacementHook() => LogCurrentPlacement();

    private static string ShotFolder(ShotDefinition shot) =>
        Path.Combine(TrainingRoot, $"{shot.shotId:00}_{Sanitize(shot.shotName)}");

    private static string Sanitize(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
        return name;
    }

    private int CountTrainingExamples(ShotDefinition shot)
    {
        if (shot == null) return 0;
        if (exampleCounts.TryGetValue(shot.shotId, out int n)) return n;
        string dir = ShotFolder(shot);
        n = Directory.Exists(dir) ? Directory.GetFiles(dir, "*.json").Length : 0;
        exampleCounts[shot.shotId] = n;
        return n;
    }
}