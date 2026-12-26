#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public static class SelectedPenMotionVisualQA
{
 const string Folder="Assets/NewUI/PaintPens/PremiumV1/";
 static int checks,hits,renders;
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 public static string Run()
 {
  checks=hits=renders=0;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  var roots=scene.GetRootGameObjects();var eventSystem=roots.SelectMany(r=>r.GetComponentsInChildren<EventSystem>(true)).First();
  var sizes=new[]{new Vector2Int(2560,1440),new Vector2Int(1280,720),new Vector2Int(2340,1080),new Vector2Int(1920,1440)};
  foreach(string mode in new[]{"Paint","Fill","Drawing"})
  {
   var original=roots.Single(r=>r.name==(mode=="Paint"?"Canvas Alphabet Selection":"Canvas GuideMode Drawing Panel"));
   var clone=UnityEngine.Object.Instantiate(original);clone.SetActive(false);
   var camGo=new GameObject("PremiumPenPreviewCamera");var cam=camGo.AddComponent<Camera>();
   cam.orthographic=true;cam.transform.position=new Vector3(0,0,-100);cam.nearClipPlane=.1f;cam.farClipPlane=300;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.magenta;
   var canvas=clone.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=10;
   try
   {
    var panel=clone.transform.Find(mode=="Paint"?"DrawingPanel":mode=="Fill"?"FillModePanel":"Mode3Panel");
    foreach(Transform child in clone.transform)child.gameObject.SetActive(child==panel);
    foreach(var b in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(b is UnityEngine.EventSystems.UIBehaviour)&&!(b is WeDraw.Mode4.AlphabetBoardLayout))b.enabled=false;
    foreach(var g in panel.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1;g.interactable=true;g.blocksRaycasts=true;}
    clone.SetActive(true);
    var pens=panel.GetComponentsInChildren<Image>(true).Where(i=>i.GetComponent<Button>()!=null&&i.sprite!=null&&AssetDatabase.GetAssetPath(i.sprite).StartsWith(Folder)).ToArray();
    Check(pens.Length==5,"Expected5 pens in "+mode);
    var state=panel.GetComponent<SelectedPenGoldenGlider>();
    var paint=panel.GetComponentInChildren<DrawingManager>(true);if(paint!=null)paint.currentBrush=DrawingManager.BrushType.Crayon;
    var fill=panel.GetComponentInChildren<ImageFillManager>(true);if(fill!=null)fill.currentMarkerType=ImageFillManager.MarkerType.Glitter;
    var free=panel.GetComponentInChildren<Mode3Manager>(true);if(free!=null)free.currentBrush=Mode3Manager.BrushType.Crayon;
    state.RefreshSelection();typeof(SelectedPenGoldenGlider).GetMethod("SetEffectTime",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(state,new object[]{.6f});
    typeof(SelectedPenGoldenGlider).GetMethod("SyncPresentation",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(state,null);
    Check(state.ActivePenIndex==1,"Selected blue pen not highlighted");
    foreach(var size in sizes)
    {
     var rt=new RenderTexture(size.x,size.y,24);cam.targetTexture=rt;cam.pixelRect=new Rect(0,0,size.x,size.y);cam.Render();
     typeof(CanvasScaler).GetMethod("Handle",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(clone.GetComponent<CanvasScaler>(),null);
     Canvas.ForceUpdateCanvases();foreach(var l in panel.GetComponentsInChildren<WeDraw.Mode4.AlphabetBoardLayout>(true).Where(l=>l.enabled))l.FitToParent();Canvas.ForceUpdateCanvases();
     foreach(var pen in pens)
     {
      Check(pen.preserveAspect && pen.type==Image.Type.Simple,"Wrong Image mode");
      Check(Mathf.Abs(pen.transform.lossyScale.x/pen.transform.lossyScale.y-1)<.001f,"Nonuniform pen scale");
      using(var mesh=new VertexHelper())
      {
       typeof(Image).GetMethod("OnPopulateMesh",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(VertexHelper)},null).Invoke(pen,new object[]{mesh});
       Check(mesh.currentVertCount==4,"Wrong pen mesh");float minX=float.MaxValue,minY=float.MaxValue,maxX=float.MinValue,maxY=float.MinValue;
       for(int k=0;k<mesh.currentVertCount;k++){var v=new UIVertex();mesh.PopulateUIVertex(ref v,k);minX=Mathf.Min(minX,v.position.x);minY=Mathf.Min(minY,v.position.y);maxX=Mathf.Max(maxX,v.position.x);maxY=Mathf.Max(maxY,v.position.y);var p=cam.WorldToScreenPoint(pen.transform.TransformPoint(v.position));Check(p.x>=0 && p.x<=size.x && p.y>=0 && p.y<=size.y,"Clipped pen "+mode+" "+pen.name+" "+size);}
       Check(Mathf.Abs((maxX-minX)/(maxY-minY)-pen.sprite.rect.width/pen.sprite.rect.height)<.002f,"Stretched pen mesh");
      }
      var point=RectTransformUtility.WorldToScreenPoint(cam,pen.rectTransform.TransformPoint(pen.rectTransform.rect.center));var data=new PointerEventData(eventSystem){position=point};var result=new List<RaycastResult>();
      clone.GetComponent<GraphicRaycaster>().Raycast(data,result);
      Check(result.Count>0 && (result[0].gameObject==pen.gameObject || result[0].gameObject.transform.IsChildOf(pen.transform)),"Pen raycast blocked "+mode+" "+pen.name+" by "+(result.Count==0?"none":result[0].gameObject.name));hits++;
     }
     cam.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();File.WriteAllBytes("ArtPreviews/SelectedPen/v1/MotionEvidence/"+mode+"-"+size.x+"x"+size.y+".png",image.EncodeToPNG());RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);cam.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);renders++;
    }
   }
   finally{UnityEngine.Object.DestroyImmediate(clone);UnityEngine.Object.DestroyImmediate(camGo);}
  }
  File.WriteAllText("ArtPreviews/SelectedPen/v1/MotionEvidence/layout-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{checks,hits,renders,sizes=new[]{"2560x1440","1280x720","2340x1080","1920x1440"}},Newtonsoft.Json.Formatting.Indented));
  return checks+" checks, "+hits+" direct canvas center raycasts, "+renders+" native renders passed";
 }
}
#endif
