#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class SatinPaletteFinalize
{
 [InitializeOnLoadMethod] static void Queue()
 {
  const string dir="ArtPreviews/Palette/Implementation/";
  if(!File.Exists(dir+"unload-request.txt")&&!File.Exists(dir+"verify-request.txt"))return;
  EditorApplication.delayCall+=()=>
  {
   try
   {
    if(EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Play/unsaved scene");
    if(File.Exists(dir+"unload-request.txt"))
    {
     File.Move(dir+"unload-request.txt",dir+"unload-started.txt");
     var errors=ShaderUtil.GetShaderMessages(Shader.Find("WeDraw/UI/SatinColourWell")).Where(m=>m.severity==UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error).Select(m=>m.message).ToArray();
     if(errors.Length>0)throw new Exception(string.Join("\n",errors));
     EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity");File.WriteAllText(dir+"unload-result.txt","Source scene unloaded cleanly. Satin shader has no compiler errors.");
    }
    else
    {
     File.Move(dir+"verify-request.txt",dir+"verify-started.txt");EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
     var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var presenters=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SatinPaletteSelection>(true)).ToArray();
     if(presenters.Length!=3)throw new Exception("Expected 3 saved presenters");
     foreach(var presenter in presenters)
     {
      var p=new SerializedObject(presenter);var slots=p.FindProperty("swatches");if(slots.arraySize!=25)throw new Exception("Missing swatches");
      for(int i=0;i<25;i++)
      {
       var slot=slots.GetArrayElementAtIndex(i);foreach(string key in new[]{"button","colourSource","selectionRoot"})if(slot.FindPropertyRelative(key).objectReferenceValue==null)throw new Exception("Missing saved reference");
       if(((GameObject)slot.FindPropertyRelative("selectionRoot").objectReferenceValue).activeSelf)throw new Exception("Serialized selection must begin hidden");
      }
     }
     if(scene.isDirty)throw new Exception("Reload dirtied source");
     File.WriteAllText(dir+"persistence-result.txt","3 saved presenters,75 fully wired scene-authored markers; clean source reload passed. Play stopped.");
    }
   }
   catch(Exception e){File.WriteAllText(dir+"finalize-failure.txt",e.ToString());}
  };
 }
}
#endif
// Verify saved scene references after scope normalization.
