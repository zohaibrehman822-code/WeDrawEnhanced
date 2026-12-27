#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class SatinPaletteRun
{
 [InitializeOnLoadMethod] static void Queue()
 {
  const string dir="ArtPreviews/Palette/Implementation/";
  if(!File.Exists(dir+"apply-request.txt"))return;
  EditorApplication.delayCall+=()=>
  {
   try
   {
    if(EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Play or unsaved user scene");
    File.Move(dir+"apply-request.txt",dir+"apply-started.txt");
    EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
    File.WriteAllText(dir+"apply-result.txt",WeDrawSatinPaletteSetup.Build());
   }
   catch(Exception e){File.WriteAllText(dir+"apply-failure.txt",e.ToString());}
  };
 }
}
#endif
