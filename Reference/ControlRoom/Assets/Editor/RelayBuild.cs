using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using System.IO;
public static class RelayBuild{
 [MenuItem("Relay/Build Windows")]
 public static void Windows(){
        PlayerSettings.companyName="West Ridge Studio";
        PlayerSettings.productName="Relay";
        PlayerSettings.fullScreenMode=UnityEngine.FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.runInBackground=true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone,ScriptingImplementation.Mono2x);
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
   if(!UnityEngine.Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   string path="Assets/Relay.unity";
   if(!File.Exists(path)){
      var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
      if(!EditorSceneManager.SaveScene(scene,path))throw new System.Exception("Scene save failed");
   }
   string folder="Builds/Win-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
   Directory.CreateDirectory(folder);
   var result=BuildPipeline.BuildPlayer(new[]{path},folder+"/Relay.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
