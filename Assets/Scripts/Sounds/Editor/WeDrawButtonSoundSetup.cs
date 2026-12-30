#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>Authors feedback without changing existing button actions or artwork.</summary>
public static class WeDrawButtonSoundSetup
{
    public const string ClipPath = "Assets/Mode4/Audio/BubbleButtonPop.wav";

    [MenuItem("Tools/WeDraw/Configure Bubble Button Sound")]
    public static void Menu() => Debug.Log(Build());

    public static string Build()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (EditorApplication.isPlaying || scene.isDirty || scene.path != "Assets/Scenes/SampleScene2.unity")
            throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var roots = scene.GetRootGameObjects();
        var buttons = roots.SelectMany(r => r.GetComponentsInChildren<Button>(true)).ToArray();
        var excluded = new HashSet<Button>();
        // Use the actual authored selection references, including the palette entrance wrappers.
        foreach (var palette in roots.SelectMany(r => r.GetComponentsInChildren<SatinPaletteSelection>(true)))
        {
            var swatches = new SerializedObject(palette).FindProperty("swatches");
            for (int i = 0; i < swatches.arraySize; i++)
                excluded.Add((Button)swatches.GetArrayElementAtIndex(i).FindPropertyRelative("button").objectReferenceValue);
        }
        foreach (var pens in roots.SelectMany(r => r.GetComponentsInChildren<SelectedPenGoldenGlider>(true)))
        {
            var entries = new SerializedObject(pens).FindProperty("pens");
            for (int i = 0; i < entries.arraySize; i++)
            {
                var image = (Image)entries.GetArrayElementAtIndex(i).FindPropertyRelative("source").objectReferenceValue;
                if (image != null) excluded.Add(image.GetComponent<Button>());
            }
        }
        // Older drawing UI has three colour selectors outside the current palette controllers.
        foreach (var b in buttons)
            if (b.transform.parent != null && b.transform.parent.name == "GamePanel" &&
                (b.name == "RedButton" || b.name == "BlueButton" || b.name == "GreenButton")) excluded.Add(b);

        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/Sounds/Mixers/WeDrawAudio.mixer");
        var group = mixer.FindMatchingGroups("Gameplay SFX").Single();
        var owner = roots.SelectMany(r => r.GetComponentsInChildren<GameAudioMixer>(true)).Single();
        var child = owner.transform.Find("Button Sound");
        AudioSource source;
        if (child == null)
        {
            var go = new GameObject("Button Sound");
            Undo.RegisterCreatedObjectUndo(go, "Add bubble button sound");
            go.transform.SetParent(owner.transform, false);
            source = Undo.AddComponent<AudioSource>(go);
        }
        else source = child.GetComponent<AudioSource>();
        Undo.RecordObject(source, "Configure bubble sound");
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = .65f;
        source.outputAudioMixerGroup = group;
        source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipPath);
        int wired = 0;
        foreach (var b in buttons)
        {
            var feedback = b.GetComponent<ButtonPressSound>();
            if (excluded.Contains(b))
            {
                if (feedback != null) Undo.DestroyObjectImmediate(feedback);
                continue;
            }
            if (feedback == null) feedback = Undo.AddComponent<ButtonPressSound>(b.gameObject);
            var data = new SerializedObject(feedback);
            data.FindProperty("source").objectReferenceValue = source;
            data.ApplyModifiedProperties();
            wired++;
        }
        EditorUtility.SetDirty(source);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Scene save failed.");
        return wired + " buttons wired; " + excluded.Count + " brush/colour selectors excluded; Gameplay SFX. " +
            (source.clip == null ? "PENDING: place generated bubble WAV at " + ClipPath + " and run setup again." : "Clip assigned.");
    }
}
#endif
