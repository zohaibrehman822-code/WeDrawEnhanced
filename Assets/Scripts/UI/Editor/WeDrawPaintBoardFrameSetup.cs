#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WeDraw.Coloring;

public static class WeDrawPaintBoardFrameSetup
{
    public const float Inset = 18f;
    [MenuItem("Tools/WeDraw/Fit Paint Board Inner Border")]
    public static void Configure() { Debug.Log(Build()); }

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play before authoring.");
        var manager = Resources.FindObjectsOfTypeAll<DrawingManager>().Single(m => m.gameObject.scene.IsValid());
        Apply(manager);
        EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        EditorSceneManager.SaveScene(manager.gameObject.scene);
        return "Paint board inner area fitted with equal18-unit borders; outer frame and controls unchanged.";
    }
    public static void Apply(DrawingManager manager)
    {
        var paper = manager.transform.parent.Find("BG/White").GetComponent<RectTransform>();
        Undo.RecordObject(paper, "Make Paint board border equal");
        paper.anchorMin = Vector2.zero; paper.anchorMax = Vector2.one; paper.pivot = new Vector2(.5f,.5f);
        paper.offsetMin = Vector2.one * Inset; paper.offsetMax = Vector2.one * -Inset;
        EditorUtility.SetDirty(paper);
        Canvas.ForceUpdateCanvases();
        foreach (var input in manager.GetComponent<ColoringModeBridge>().pictures.Take(10))
        {
            if (input.paintBounds != paper) continue;
            var rect = input.originalOutline.rectTransform;
            Undo.RecordObject(rect, "Fit drawing inside Paint board");
            rect.localPosition = rect.parent.InverseTransformPoint(paper.TransformPoint(paper.rect.center));
            var display = ColoringBoardMesh.DisplayArtwork(input.picture.artworkUv, paper.rect.size,
                input.picture.Width / (float)input.picture.Height);
            rect.sizeDelta = Vector2.Scale(paper.rect.size, display.size);
            EditorUtility.SetDirty(rect);
        }
    }
}
#endif
