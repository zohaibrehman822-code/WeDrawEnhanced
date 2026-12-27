#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authors separate entrance transforms; never creates UI at runtime.</summary>
public static class WeDrawPaletteMotionSetup
{
    [MenuItem("Tools/WeDraw/Separate Palette Entrance and Selection Motion")]
    public static void Menu() { Debug.Log(Build()); }

    public static int EnsureSeparated(Transform panel, HashSet<ulong> changed = null)
    {
        var state=panel.GetComponent<SatinPaletteSelection>();
        var motion=panel.GetComponent<PaintScreenAnimationController>();
        if(state==null || motion==null)return 0;
        var slots=new SerializedObject(state).FindProperty("swatches");
        var sources=new HashSet<RectTransform>();
        for(int i=0;i<slots.arraySize;i++)
            sources.Add(((Image)slots.GetArrayElementAtIndex(i).FindPropertyRelative("colourSource").objectReferenceValue).rectTransform);
        var data=new SerializedObject(motion);var pieces=data.FindProperty("palette");int count=0;
        for(int i=0;i<pieces.arraySize;i++)
        {
            var field=pieces.GetArrayElementAtIndex(i).FindPropertyRelative("rect");var source=(RectTransform)field.objectReferenceValue;
            if(!sources.Contains(source))continue;
            var parent=source.parent;
            changed?.Add(GlobalObjectId.GetGlobalObjectIdSlow(source).targetObjectId);
            changed?.Add(GlobalObjectId.GetGlobalObjectIdSlow(parent).targetObjectId);
            changed?.Add(GlobalObjectId.GetGlobalObjectIdSlow(motion).targetObjectId);
            var go=new GameObject("PaletteEntrance_"+i.ToString("00"),typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go,"Separate palette entrance from selection");go.layer=source.gameObject.layer;
            var wrapper=go.GetComponent<RectTransform>();wrapper.SetParent(parent,false);wrapper.SetSiblingIndex(source.GetSiblingIndex());
            wrapper.anchorMin=source.anchorMin;wrapper.anchorMax=source.anchorMax;wrapper.pivot=source.pivot;
            wrapper.sizeDelta=source.sizeDelta;wrapper.anchoredPosition3D=source.anchoredPosition3D;
            wrapper.localRotation=source.localRotation;wrapper.localScale=source.localScale;
            Undo.SetTransformParent(source,wrapper,"Keep original colour button inside entrance wrapper");Undo.RecordObject(source,"Fit colour button to entrance wrapper");
            source.anchorMin=Vector2.zero;source.anchorMax=Vector2.one;source.offsetMin=Vector2.zero;source.offsetMax=Vector2.zero;
            source.localRotation=Quaternion.identity;source.localScale=Vector3.one;
            var position=source.anchoredPosition3D;position.z=0;source.anchoredPosition3D=position;
            field.objectReferenceValue=wrapper;EditorUtility.SetDirty(source);count++;
        }
        data.ApplyModifiedProperties();return count;
    }

    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty||scene.path!="Assets/Scenes/SampleScene2.unity")throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var components=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Where(c=>c!=null).ToArray();
        var buttons=components.OfType<Button>().ToDictionary(b=>b,b=>EditorJsonUtility.ToJson(b));
        var images=components.Where(c=>c is Image || c is RawImage).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
        var changed=new HashSet<ulong>();int count=0;
        foreach(var state in components.OfType<SatinPaletteSelection>())
        {count+=EnsureSeparated(state.transform,changed);changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(state).targetObjectId);}
        foreach(var pair in buttons)if(EditorJsonUtility.ToJson(pair.Key)!=pair.Value)throw new Exception("Button action changed");
        foreach(var pair in images)if(EditorJsonUtility.ToJson(pair.Key)!=pair.Value)throw new Exception("Artwork or colour Image changed");
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene save failed");
        File.WriteAllText("ArtPreviews/Palette/SoftPop/authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{wrappersAdded=count,allowedOriginalBlocks=changed,buttonsUnchanged=buttons.Count,imagesUnchanged=images.Count},Newtonsoft.Json.Formatting.Indented));
        return count+" entrance wrappers authored; original colours, sprites and Button actions unchanged.";
    }
}
#endif
