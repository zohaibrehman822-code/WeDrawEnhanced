#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Mode4;

// Scene authoring only: fixed reference coordinates with viewport-edge anchors.
public static class WeDrawModeBoardAnchorsSetup
{
    static readonly Vector2 Design = new Vector2(829.2935f,466.4776f);
    [MenuItem("Tools/WeDraw/Anchor First Three Drawing Panels")]
    public static void Configure(){Debug.Log(Build());}
    public static string Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before authoring.");
        var canvas=Resources.FindObjectsOfTypeAll<Canvas>().Single(c=>c.gameObject.scene.IsValid()&&c.name=="Canvas");
        if(canvas.gameObject.scene.path!="Assets/Scenes/SampleScene2.unity")throw new InvalidOperationException("Open SampleScene2.");
        Canvas.ForceUpdateCanvases();
        if(Mathf.Abs(((RectTransform)canvas.transform).rect.width/((RectTransform)canvas.transform).rect.height-16f/9f)>.002f)
            throw new InvalidOperationException("Use a16:9 Game view for reference authoring.");
        float maximum=0;int measured=0;
        foreach(var name in new[]{"DrawingPanel","FillModePanel","Mode3Panel"})
        {
            var panel=(RectTransform)canvas.transform.Find(name);
            var before=panel.GetComponentsInChildren<RectTransform>(true).ToDictionary(r=>r,r=>{var p=new Vector3[4];r.GetWorldCorners(p);return p;});
            var backdrop=panel.Find("Image").GetComponent<Image>();
            var reference=panel.Find(name=="DrawingPanel"?"PaintReference":"BoardReference") as RectTransform;
            if(reference==null)
            {
                var design=panel.rect.size;
                reference=NewGroup("BoardReference",panel,design,1,new Vector2(.5f,.5f),Vector2.zero);
                foreach(var t in panel.Cast<Transform>().Where(t=>t!=reference&&t!=backdrop.transform).ToArray())MoveWithPose(t,reference);
                Undo.RecordObject(panel,"Uniform drawing panel");
                panel.anchorMin=panel.anchorMax=panel.pivot=Vector2.one*.5f;panel.anchoredPosition=Vector2.zero;
                var layout=Undo.AddComponent<AlphabetBoardLayout>(panel.gameObject);
                var so=new SerializedObject(layout);so.FindProperty("background").objectReferenceValue=backdrop;so.ApplyModifiedProperties();
                reference.localScale=Vector3.one*(1600/design.x);
                backdrop.rectTransform.anchorMin=backdrop.rectTransform.anchorMax=backdrop.rectTransform.pivot=Vector2.one*.5f;
                backdrop.rectTransform.anchoredPosition=Vector2.zero;backdrop.rectTransform.localScale=Vector3.one*1.17f;
                backdrop.preserveAspect=true;backdrop.raycastTarget=false;layout.FitToParent();
            }
            var scale=1600/reference.rect.width;
            var left=panel.Find("LeftPaletteAnchor") as RectTransform;
            if(left==null)left=NewGroup("LeftPaletteAnchor",panel,reference.rect.size,scale,new Vector2(0,.5f),new Vector2(800,0));
            var right=panel.Find("RightToolsAnchor") as RectTransform;
            if(right==null)right=NewGroup("RightToolsAnchor",panel,reference.rect.size,scale,new Vector2(1,.5f),new Vector2(-800,0));
            foreach(var t in reference.Cast<Transform>().ToArray())
            {
                if(t.name.StartsWith("Scroll View")||t.name=="Image (2)")MoveWithPose(t,left);
                else if(new[]{"Solid","Crayon","Spray","Marker","Pencil","Setting","PauseButton","PauseButton (1)","Eraser Button","Eraser Button (1)","RefreshButton","RefreshButton (1)","ScreenshotButton","ClearCanvasButton"}.Contains(t.name))MoveWithPose(t,right);
            }
            if(panel.GetComponent<RectMask2D>()==null)Undo.AddComponent<RectMask2D>(panel.gameObject);
            foreach(var img in right.GetComponentsInChildren<Image>(true))
                if(img.sprite!=null&&img.type==Image.Type.Simple){Undo.RecordObject(img,"Preserve tool icon aspect");img.preserveAspect=true;EditorUtility.SetDirty(img);}
            Canvas.ForceUpdateCanvases();
            foreach(var pair in before)
            {
                if(pair.Key==panel||pair.Key==backdrop.rectTransform)continue;
                var p=new Vector3[4];pair.Key.GetWorldCorners(p);for(int i=0;i<4;i++)maximum=Mathf.Max(maximum,(p[i]-pair.Value[i]).magnitude);measured++;
            }
        }
        if(maximum>.05f)throw new InvalidOperationException("Reference layout drift="+maximum);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);EditorSceneManager.SaveScene(canvas.gameObject.scene);
        return "Anchored left palette and right tools for all3 modes; "+measured+" reference rectangles checked, max drift="+maximum;
    }
    static RectTransform NewGroup(string name,RectTransform parent,Vector2 size,float scale,Vector2 anchor,Vector2 position)
    {
        var go=new GameObject(name,typeof(RectTransform));Undo.RegisterCreatedObjectUndo(go,"Author edge anchor group");go.layer=parent.gameObject.layer;
        var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=anchor;r.pivot=Vector2.one*.5f;r.sizeDelta=size;r.anchoredPosition=position;r.localScale=Vector3.one*scale;return r;
    }
    static void MoveWithPose(Transform t,Transform parent)
    {
        var r=t as RectTransform;var pos=r!=null?r.anchoredPosition3D:t.localPosition;
        var min=r!=null?r.anchorMin:Vector2.zero;var max=r!=null?r.anchorMax:Vector2.zero;var size=r!=null?r.sizeDelta:Vector2.zero;var pivot=r!=null?r.pivot:Vector2.zero;
        var scale=t.localScale;var rotation=t.localRotation;
        Undo.SetTransformParent(t,parent,"Anchor existing controls");
        if(r!=null){r.anchorMin=min;r.anchorMax=max;r.pivot=pivot;r.sizeDelta=size;r.anchoredPosition3D=pos;}else t.localPosition=pos;
        t.localScale=scale;t.localRotation=rotation;EditorUtility.SetDirty(t);
    }
}
#endif
