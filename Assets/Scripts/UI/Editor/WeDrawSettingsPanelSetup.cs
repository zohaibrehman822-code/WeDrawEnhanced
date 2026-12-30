#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
public static class WeDrawSettingsPanelSetup
{
 public const string Folder="Assets/Mode4/sprites/SettingsPanel/";
 [MenuItem("Tools/WeDraw/Apply Approved Music Sound Settings Panel")]
 public static void Menu(){Debug.Log(Build());}
 public static string Build(){return WeDrawSettingsExactSetup.Build();}
}
#endif
