#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Adds animation references/groups only; existing artwork, transforms and audio controls stay authored as-is.</summary>
public static class WeDrawSettingsAnimationSetup
{
    [MenuItem("Tools/WeDraw/Animations/Settings Opening and Closing")]
    static void Menu() => Debug.Log(Build());

    static CanvasGroup Group(GameObject go)
    {
        var group = go.GetComponent<CanvasGroup>();
        return group != null ? group : Undo.AddComponent<CanvasGroup>(go);
    }

    public static string Build()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (EditorApplication.isPlaying || scene.isDirty || scene.path != "Assets/Scenes/SampleScene2.unity")
            throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var panel = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<SettingsPanelView>(true)).Single();
        if (panel.gameObject.activeSelf) throw new InvalidOperationException("Settings must be saved inactive.");
        var allowed = panel.GetComponentsInChildren<Component>(true).Where(c => c != null)
            .Select(c => GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId.ToString())
            .Concat(panel.GetComponentsInChildren<Transform>(true).Select(t => GlobalObjectId.GetGlobalObjectIdSlow(t.gameObject).targetObjectId.ToString())).ToArray();
        var content = panel.transform.Find("PremiumContent");
        var close = content.Find("Close").GetComponent<Button>();
        var music = content.Find("MusicRow/AudioButton").GetComponent<Button>();
        var sound = content.Find("SoundRow/AudioButton").GetComponent<Button>();
        string musicBefore = EditorJsonUtility.ToJson(music), soundBefore = EditorJsonUtility.ToJson(sound);
        var rects = panel.GetComponentsInChildren<RectTransform>(true)
            .ToDictionary(r => r, r => EditorJsonUtility.ToJson(r));
        var images = panel.GetComponentsInChildren<Image>(true)
            .ToDictionary(i => i, i => EditorJsonUtility.ToJson(i));
        var controller = panel.GetComponent<SettingsPanelAnimationController>();
        bool created = controller == null;
        if (created) controller = Undo.AddComponent<SettingsPanelAnimationController>(panel.gameObject);
        var serialized = new SerializedObject(controller);
        if (created)
        {
            var source = new SerializedObject(close);
            serialized.CopyFromSerializedProperty(source.FindProperty("m_OnClick"));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Undo.RecordObject(close, "Defer original Settings Close until exit finishes");
            close.onClick = new Button.ButtonClickedEvent();
            UnityEventTools.AddPersistentListener(close.onClick, controller.Close);
            EditorUtility.SetDirty(close);
        }
        var dim = panel.transform.Find("AnimationDimmer");
        if (dim == null)
        {
            var go = new GameObject("AnimationDimmer", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(go, "Authored Settings transition dimmer");
            go.layer = panel.gameObject.layer; go.transform.SetParent(panel.transform, false); go.transform.SetAsFirstSibling();
            var r = (RectTransform)go.transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>(); image.color = new Color(0f, 0f, 0f, .18f); image.raycastTarget = false;
            var g = go.GetComponent<CanvasGroup>(); g.alpha = 0f; g.interactable = false; g.blocksRaycasts = false;
            dim = go.transform;
        }
        serialized.Update();
        foreach (var item in new[] { ("frame", "PanelFrame"), ("heading", "TitlePlaque"), ("music", "MusicRow"), ("sound", "SoundRow"), ("close", "Close") })
        {
            var target = content.Find(item.Item2);
            var part = serialized.FindProperty(item.Item1);
            part.FindPropertyRelative("rect").objectReferenceValue = target.GetComponent<RectTransform>();
            if (item.Item1 != "frame") part.FindPropertyRelative("group").objectReferenceValue = Group(target.gameObject);
        }
        serialized.FindProperty("contentGroup").objectReferenceValue = Group(content.gameObject);
        serialized.FindProperty("skyGroup").objectReferenceValue = Group(panel.transform.Find("SkyBackground").gameObject);
        serialized.FindProperty("interactionGroup").objectReferenceValue = Group(panel.gameObject);
        serialized.FindProperty("dimmer").objectReferenceValue = dim.GetComponent<CanvasGroup>();
        serialized.FindProperty("underlay").objectReferenceValue = panel.GetComponent<Image>();
        var controls = serialized.FindProperty("controls"); controls.arraySize = 3;
        controls.GetArrayElementAtIndex(0).objectReferenceValue = music;
        controls.GetArrayElementAtIndex(1).objectReferenceValue = sound;
        controls.GetArrayElementAtIndex(2).objectReferenceValue = close;
        serialized.FindProperty("backfill").objectReferenceValue = Backfill(content);
        var backing = serialized.FindProperty("backfillParts"); backing.arraySize = 4;
        string[] backingNames = { "Heading", "Close", "Music", "Sound" };
        for (int i = 0; i < backingNames.Length; i++)
            backing.GetArrayElementAtIndex(i).FindPropertyRelative("rect").objectReferenceValue = content.Find("AnimationBackfill/" + backingNames[i]).GetComponent<RectTransform>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
        foreach (var item in images) if (!item.Key.transform.IsChildOf(content.Find("AnimationBackfill")) && EditorJsonUtility.ToJson(item.Key) != item.Value) throw new Exception("Existing Settings Image changed");
        foreach (var item in rects) if (item.Key != panel.transform && item.Key != content && !item.Key.IsChildOf(content.Find("AnimationBackfill")) && EditorJsonUtility.ToJson(item.Key) != item.Value) throw new Exception("Existing Settings pose/hierarchy changed: " + item.Key.name);
        if (EditorJsonUtility.ToJson(music) != musicBefore || EditorJsonUtility.ToJson(sound) != soundBefore) throw new Exception("Existing audio Button changed");
        Directory.CreateDirectory("ArtPreviews/Settings/Animation");
        File.WriteAllText("ArtPreviews/Settings/Animation/authoring.json", Newtonsoft.Json.JsonConvert.SerializeObject(new
        {
            allowedOriginalBlocks = allowed, originalImages = images.Count, originalTransforms = rects.Count,
            rootRectId = GlobalObjectId.GetGlobalObjectIdSlow(panel.transform).targetObjectId.ToString(),
            contentRectId = GlobalObjectId.GetGlobalObjectIdSlow(content).targetObjectId.ToString(),
            closeButtonId = GlobalObjectId.GetGlobalObjectIdSlow(close).targetObjectId.ToString(),
            musicButtonUnchanged = true, soundButtonUnchanged = true,
            originalClosePreservedAfterExit = created || serialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls").arraySize > 0,
            newVisual = "One invisible-at-rest, non-raycast transition dimmer; no reparenting or runtime UI creation."
        }, Newtonsoft.Json.Formatting.Indented));
        EditorUtility.SetDirty(controller); EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Settings animation save failed");
        return "Settings opening/closing authored; original artwork, poses, audio buttons and final Close action preserved.";
    }

    static CanvasGroup Backfill(Transform content)
    {
        var holder = content.Find("AnimationBackfill");
        if (holder == null)
        {
            var go = new GameObject("AnimationBackfill", typeof(RectTransform), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(go, "Authored transition backing");
            go.layer = 5; go.transform.SetParent(content, false); go.transform.SetAsFirstSibling();
            var r = (RectTransform)go.transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            holder = go.transform;
        }
        var group = holder.GetComponent<CanvasGroup>(); group.alpha = 0f; group.interactable = false; group.blocksRaycasts = false;
        string folder = "Assets/Mode4/sprites/SettingsPanel/";
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "SettingsApprovedParts-v2.png");
        var names = new[] { "StillHeading", "StillClose", "Heading", "Close", "Music", "Sound" };
        var boxes = new[] { new Rect(499,101,680,63), new Rect(1250,134,151,30), new Rect(499,101,680,185), new Rect(1250,134,151,150), new Rect(321,312,1029,220), new Rect(321,551,1029,220) };
        for (int i = 0; i < names.Length; i++)
        {
            var t = holder.Find(names[i]);
            if (t == null)
            {
                var go = new GameObject(names[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                Undo.RegisterCreatedObjectUndo(go, "Authored transition backing area"); go.layer = 5; go.transform.SetParent(holder, false); t = go.transform;
            }
            if (i < 2) t.SetSiblingIndex(i);
            var box = boxes[i];
            var r = (RectTransform)t; r.anchorMin = new Vector2(box.x / 1672f, 1f - box.yMax / 941f);
            r.anchorMax = new Vector2(box.xMax / 1672f, 1f - box.y / 941f); r.offsetMin = r.offsetMax = Vector2.zero;
            string path = folder + "AnimationBackfill-" + names[i] + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(Shader.Find("WeDraw/UI/SettingsAnimationBackfill")); AssetDatabase.CreateAsset(material, path); }
            material.SetTexture("_Atlas", atlas);
            material.SetVector("_Box", new Vector4(box.x / 1672f, 1f - box.yMax / 941f, box.width / 1672f, box.height / 941f));
            material.SetVector("_SampleX", new Vector4((box.x - 10f) / 1672f, (box.xMax + 10f) / 1672f, 0f, 0f));
            EditorUtility.SetDirty(material); AssetDatabase.SaveAssetIfDirty(material);
            var image = t.GetComponent<Image>(); image.material = material; image.raycastTarget = false; image.color = Color.white;
        }
        return group;
    }
}
#endif
