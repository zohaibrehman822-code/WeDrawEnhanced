#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Mode4;

public static class WeDrawPaintReferenceSetup
{
    const string Folder="Assets/NewUI/PaintPens";
    sealed class Pose
    {
        public Transform target;
        public Vector3 position,scale;
        public Quaternion rotation;
        public Vector2 min,max,pivot,size;
        public bool isRect;
        public Pose(Transform t)
        {
            target=t;position=t.localPosition;scale=t.localScale;rotation=t.localRotation;
            var r=t as RectTransform;isRect=r!=null;
            if(r!=null){position=r.anchoredPosition3D;min=r.anchorMin;max=r.anchorMax;pivot=r.pivot;size=r.sizeDelta;}
        }
        public void Restore()
        {
            var r=target as RectTransform;
            if(r!=null){r.anchorMin=min;r.anchorMax=max;r.pivot=pivot;r.sizeDelta=size;r.anchoredPosition3D=position;}
            else target.localPosition=position;
            target.localScale=scale;target.localRotation=rotation;
        }
    }
    [MenuItem("Tools/WeDraw/Anchor Existing Paint Layout")]
    public static void Configure(){Debug.Log(Build());}

    public static string Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before authoring.");
        var manager=Resources.FindObjectsOfTypeAll<DrawingManager>().Single(m=>m.gameObject.scene.IsValid());
        Transform panel=manager.transform;while(panel!=null&&panel.name!="DrawingPanel")panel=panel.parent;
        if(panel==null)throw new InvalidOperationException("DrawingPanel missing.");
        var root=(RectTransform)panel;var reference=panel.Find("PaintReference") as RectTransform;
        var backdrop=panel.Find("Image").GetComponent<Image>();
        Canvas.ForceUpdateCanvases();
        Vector2 design=reference!=null?reference.rect.size:root.rect.size;
        if(Mathf.Abs(design.x/design.y-16f/9f)>.001f)
            throw new InvalidOperationException("Use a16:9 Game view for initial anchoring.");
        var oldRects=panel.GetComponentsInChildren<RectTransform>(true).Where(r=>r!=root&&r!=backdrop.rectTransform).ToArray();
        var before=oldRects.ToDictionary(r=>r,r=>{var corners=new Vector3[4];r.GetWorldCorners(corners);return corners;});
        if(reference==null)
        {
            var go=new GameObject("PaintReference",typeof(RectTransform),typeof(RectMask2D));
            Undo.RegisterCreatedObjectUndo(go,"Anchor existing Paint composition");
            go.layer=panel.gameObject.layer;go.transform.SetParent(panel,false);reference=(RectTransform)go.transform;
            reference.anchorMin=reference.anchorMax=reference.pivot=new Vector2(.5f,.5f);
            reference.anchoredPosition=Vector2.zero;reference.sizeDelta=design;
            var children=panel.Cast<Transform>().Where(t=>t!=reference&&t!=backdrop.transform).ToArray();
            foreach(var child in children)
            {
                var pose=new Pose(child);Undo.SetTransformParent(child,reference,"Preserve Paint positions");pose.Restore();
            }
        }
        Undo.RecordObject(root,"Uniform Paint anchoring");
        root.anchorMin=root.anchorMax=root.pivot=new Vector2(.5f,.5f);root.anchoredPosition=Vector2.zero;
        var layout=panel.GetComponent<AlphabetBoardLayout>();
        if(layout==null)layout=Undo.AddComponent<AlphabetBoardLayout>(panel.gameObject);
        var so=new SerializedObject(layout);so.FindProperty("background").objectReferenceValue=backdrop;so.ApplyModifiedProperties();
        Undo.RecordObject(reference,"Keep original Paint units");
        reference.localScale=Vector3.one*(1600f/design.x);
        Undo.RecordObject(backdrop.rectTransform,"Preserve background aspect");
        backdrop.rectTransform.anchorMin=backdrop.rectTransform.anchorMax=backdrop.rectTransform.pivot=new Vector2(.5f,.5f);
        backdrop.rectTransform.anchoredPosition=Vector2.zero;backdrop.rectTransform.localScale=Vector3.one*1.17f;
        backdrop.preserveAspect=true;backdrop.raycastTarget=false;
        layout.FitToParent();Canvas.ForceUpdateCanvases();

        AssetDatabase.ImportAsset(Folder+"/ApprovedTools.png",ImportAssetOptions.ForceSynchronousImport);
        var sprites=AssetDatabase.LoadAllAssetsAtPath(Folder+"/ApprovedTools.png").OfType<Sprite>().ToDictionary(s=>s.name);
        string[] names={"Solid","Crayon","Marker","Spray","Pencil"};
        string[] art={"Paint_Brush","Paint_CrayonBlue","Paint_MarkerPink","Paint_PencilGreen","Paint_CrayonYellow"};
        for(int i=0;i<names.Length;i++)
        {
            var image=manager.brushButtons.Single(t=>t.name==names[i]).GetComponent<Image>();
            Undo.RecordObject(image,"Replace only Paint pen");
            image.sprite=sprites[art[i]];image.preserveAspect=true;EditorUtility.SetDirty(image);
        }
        foreach(string name in new[]{"Image (1)","Image (2)","BackButton","Setting","RefreshButton","Eraser Button"})
        {
            var t=reference.Find(name);if(t==null)continue;
            var image=t.GetComponent<Image>();Undo.RecordObject(image,"Preserve UI sprite proportions");
            image.preserveAspect=true;EditorUtility.SetDirty(image);
        }
        // Same frame pixels; slicing keeps the old rectangle without stretching its corners.
        var honeyFrame = WeDrawBoardFrameSetup.ImportSprite();
        var frame=reference.Find("BG").GetComponent<Image>();Undo.RecordObject(frame,"Preserve existing frame corners");
        frame.sprite=honeyFrame;frame.type=Image.Type.Sliced;frame.preserveAspect=false;
        EditorUtility.SetDirty(frame);EditorUtility.SetDirty(layout);EditorUtility.SetDirty(reference);
        Canvas.ForceUpdateCanvases();
        float maximum=0;
        foreach(var pair in before)
        {
            var corners=new Vector3[4];pair.Key.GetWorldCorners(corners);
            for(int i=0;i<4;i++)maximum=Mathf.Max(maximum,(corners[i]-pair.Value[i]).magnitude);
        }
        Directory.CreateDirectory("Temp/PaintReference");
        File.WriteAllText("Temp/PaintReference/authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(
            new{reference=design.ToString(),checkedRectangles=before.Count,maxWorldCornerDrift=maximum}));
        if(maximum>.05f)throw new InvalidOperationException("Existing Paint geometry moved by "+maximum);
        WeDrawPaintBoardFrameSetup.Apply(manager);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);EditorSceneManager.SaveScene(panel.gameObject.scene);
        return "Replaced only Paint pens and anchored the existing composition; original rectangles retained.";
    }
}
#endif

