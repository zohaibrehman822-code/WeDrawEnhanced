#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public static class SatinPaletteInspection
{
 [InitializeOnLoadMethod]
 static void Queue()
 {
  if(!File.Exists("ArtPreviews/Palette/Implementation/inspect-request.txt"))return;
  EditorApplication.delayCall+=()=>
  {
   try
   {
    if(EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Existing Play/unsaved scene");
    File.Move("ArtPreviews/Palette/Implementation/inspect-request.txt","ArtPreviews/Palette/Implementation/inspect-started.txt");
    var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!="Assets/Scenes/SampleScene2.unity")scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
    var roots=scene.GetRootGameObjects();var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
    var panels=new[]{roots.Single(r=>r.name=="Canvas Alphabet Selection").transform.Find("DrawingPanel"),guide.Find("FillModePanel"),guide.Find("Mode3Panel")};
    var report=panels.Select(p=>
    {
     var motion=p.GetComponent<PaintScreenAnimationController>();var so=new SerializedObject(motion);var rt=(RectTransform)so.FindProperty("paletteBacking.rect").objectReferenceValue;
     var buttons=p.GetComponentsInChildren<Button>(true).Where(b=>b.GetComponent<ColorButton>()!=null||b.GetComponent<ColorButtonFillMode>()!=null||b.GetComponent<Mode3ColorButton>()!=null).ToArray();
     return new{panel=p.name,dock=rt.name,dockRect=rt.rect.ToString(),dockImage=rt.GetComponent<Image>()==null?"none":EditorJsonUtility.ToJson(rt.GetComponent<Image>()),slots=buttons.Select(b=>new{name=b.name,id=GlobalObjectId.GetGlobalObjectIdSlow(b).targetObjectId,image=EditorJsonUtility.ToJson(b.GetComponent<Image>()),rect=((RectTransform)b.transform).rect.ToString(),children=b.transform.childCount,parent=b.transform.parent.name}).ToArray()};
    }).ToArray();
    File.WriteAllText("ArtPreviews/Palette/Implementation/inspection.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
   }
   catch(Exception e){File.WriteAllText("ArtPreviews/Palette/Implementation/inspection-failure.txt",e.ToString());}
  };
 }
}
#endif
