using System;
using Unity.InferenceEngine; // Sentis 2.2 and newer (package com.unity.ai.inference)
using UnityEditor;
using UnityEngine;

public partial class CinematicToolWindow
{
    private Model runtimeModel;
    private Worker worker;
    [SerializeField] private bool useML = true;

    partial void InitMLModel()
    {
        ShutdownMLModel();

        string[] guids = AssetDatabase.FindAssets("cinematic_framing t:ModelAsset");
        if (guids.Length == 0) return;

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        try
        {
            var asset = AssetDatabase.LoadAssetAtPath<ModelAsset>(path);
            runtimeModel = ModelLoader.Load(asset);
            worker = new Worker(runtimeModel, BackendType.CPU);
            Debug.Log("[CinematicTool] ML model loaded from" + path);
        }
        catch (Exception ex)
        {
            Debug.LogError("[CinematicTool] Couldn not load" + path + ": " + ex.Message);
            ShutdownMLModel();
        }
    }

    partial void ShutdownMLModel()
    {
        worker?.Dispose();
        worker = null;
        runtimeModel = null;
    }

    partial void RefineWithML(ref CameraTransform placement)
    {
        if (worker == null || !useML || selectedSubject == null || selectedShot == null) return;

        Transform subject = selectedSubject.transform;
        float[] input = CinematicFeatures.EncodeInput(subject, selectedShot.shotId, placement, GetEyeHeight(subject));

        using var inputTensor = new Tensor<float>(
            new TensorShape(1, CinematicFeatures.InputSize), input);
        worker.Schedule(inputTensor);

        var output = worker.PeekOutput() as Tensor<float>;
        float[] delta = output.DownloadToArray();

        if (delta.Length != CinematicFeatures.OutputSize)
        {
            Debug.LogError($"[CinematicTool] Model returned {delta.Length} values, expected "
                           + $"{CinematicFeatures.OutputSize}. Retrain with the current train.py.");
            return;
        }

        placement = CinematicFeatures.ApplyDelta(subject, placement, delta);

    }

    partial void DrawMLPanel()
    {
        EditorGUILayout.LabelField("ML Refinement", EditorStyles.boldLabel);
        if (worker == null)
        {
            EditorGUILayout.HelpBox(
                "No model loaded. Train (Phase 10), then copy cinematic_framing.onnx "
                + "into Assets/CinematicTool/Models/.", MessageType.Info);
            if (GUILayout.Button("Reload Model")) InitMLModel();
            return;
        }

        EditorGUI.BeginChangeCheck();
        useML = EditorGUILayout.Toggle("Use ML", useML);
        if (EditorGUI.EndChangeCheck()) RequestCameraPlacement();
        if (GUILayout.Button("Reload Model"))
        {
            InitMLModel();
            RequestCameraPlacement();

        }
    }
}
