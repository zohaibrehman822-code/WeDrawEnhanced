#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
public static class GoldenGliderGifPreview
{
 static GameObject clone,camObject;
 static Camera cam;
 static RenderTexture target;
 static Image selected;
 static Image[] halos;
 static Material glider,haloMaterial;
 static readonly Rect CaptureRect=new Rect(2110,480,440,720);
 public static string Start()
 {
  if(EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Preserve unsaved work first");
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
  var root=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Single(x=>x.name=="Canvas Alphabet Selection");
  clone=UnityEngine.Object.Instantiate(root);clone.name="PreviewOnlyGoldenGlider";clone.SetActive(false);
  var panel=clone.transform.Find("DrawingPanel");foreach(Transform child in clone.transform)child.gameObject.SetActive(child==panel);
  foreach(var b in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(b is UnityEngine.EventSystems.UIBehaviour)&&!(b is WeDraw.Mode4.AlphabetBoardLayout))b.enabled=false;
  foreach(var g in panel.GetComponentsInChildren<CanvasGroup>(true))g.alpha=1;
  var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Scripts/UI/Editor/SelectedPenPreview/GoldenGliderPreview.shader");
  if(shader==null||!shader.isSupported)throw new Exception("Preview shader unavailable");
  selected=panel.GetComponentsInChildren<Image>(true).Single(i=>i.sprite!=null && i.sprite.name=="Paint_CrayonBlue");
  var pos=selected.rectTransform.anchoredPosition;selected.rectTransform.anchoredPosition=new Vector2(pos.x-20,pos.y);
  glider=new Material(shader);var r=selected.sprite.rect;var t=selected.sprite.texture;glider.SetVector("_SourceRect",new Vector4(r.x/t.width,r.y/t.height,r.width/t.width,r.height/t.height));selected.material=glider;
  haloMaterial=new Material(shader);haloMaterial.SetFloat("_Silhouette",1);
  halos=new Image[3];float[] sizes={1.045f,1.028f,1.013f};float[] alphas={.10f,.18f,.65f};
  for(int k=0;k<halos.Length;k++)
  {
   var go=new GameObject("PreviewOnlyGoldRim"+k,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(selected.transform.parent,false);go.transform.SetSiblingIndex(selected.transform.GetSiblingIndex());
   var image=go.GetComponent<Image>();image.sprite=selected.sprite;image.preserveAspect=true;image.material=haloMaterial;image.raycastTarget=false;image.color=new Color(1,.72f,.19f,alphas[k]);
   var a=image.rectTransform;var b=selected.rectTransform;a.anchorMin=b.anchorMin;a.anchorMax=b.anchorMax;a.pivot=b.pivot;a.sizeDelta=b.sizeDelta;a.anchoredPosition3D=b.anchoredPosition3D;a.localScale=b.localScale*sizes[k];a.localRotation=b.localRotation;halos[k]=image;
  }
  camObject=new GameObject("GoldenGliderPreviewCamera");cam=camObject.AddComponent<Camera>();cam.orthographic=true;cam.transform.position=new Vector3(0,0,-100);cam.nearClipPlane=.1f;cam.farClipPlane=300;
  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.magenta;
  var canvas=clone.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=10;
  target=new RenderTexture(2560,1440,24);cam.targetTexture=target;cam.pixelRect=new Rect(0,0,2560,1440);clone.SetActive(true);cam.Render();
  typeof(CanvasScaler).GetMethod("Handle",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(clone.GetComponent<CanvasScaler>(),null);Canvas.ForceUpdateCanvases();
  foreach(var l in panel.GetComponentsInChildren<WeDraw.Mode4.AlphabetBoardLayout>(true).Where(l=>l.enabled))l.FitToParent();Canvas.ForceUpdateCanvases();
  Frame(.6f,"ArtPreviews/SelectedPen/v1/GoldenGlider-still.png");return "Preview ready; selected blue crayon only; source scene not saved";
 }
 static void Frame(float seconds,string path)
 {
  float cycle=seconds%2.4f;glider.SetFloat("_Phase",Mathf.Lerp(-.16f,1.16f,Mathf.SmoothStep(0,1,Mathf.Clamp01(cycle/1.25f))));glider.SetFloat("_Clock",seconds);
  Canvas.ForceUpdateCanvases();cam.Render();var previous=RenderTexture.active;RenderTexture.active=target;
  var image=new Texture2D((int)CaptureRect.width,(int)CaptureRect.height,TextureFormat.RGB24,false);image.ReadPixels(CaptureRect,0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);RenderTexture.active=previous;
 }
 public static string Capture(int start,int count)
 {
  Directory.CreateDirectory("Temp/SelectedPenPreview/frames");for(int frame=start;frame<start+count;frame++)Frame(frame/25f,"Temp/SelectedPenPreview/frames/"+frame.ToString("000")+".png");return count+" preview frames captured";
 }
 public static string Finish()
 {
  UnityEngine.Object.DestroyImmediate(clone);UnityEngine.Object.DestroyImmediate(camObject);UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(glider);UnityEngine.Object.DestroyImmediate(haloMaterial);
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity");return "Temporary preview cleared; Splash restored, no source scene save";
 }
}
#endif
