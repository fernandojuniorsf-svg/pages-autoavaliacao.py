using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class LaurinhaBuild {
 public static void Build() {
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var cam=new GameObject("Camera").AddComponent<Camera>();
  cam.orthographic=true; cam.backgroundColor=new Color(.35f,.19f,.48f);
  cam.transform.position=new Vector3(0,0,-10);
  new GameObject("Build diagnostic").AddComponent<LaurinhaDiagnostic>();
  Directory.CreateDirectory("Assets/Scenes");
  EditorSceneManager.SaveScene(scene,"Assets/Scenes/CloudDiagnostic.unity");
  PlayerSettings.productName="Laurinha Play - Cloud Diagnostic";
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
  Directory.CreateDirectory("build/WebGL");
  var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/CloudDiagnostic.unity"},"build/WebGL",BuildTarget.WebGL,BuildOptions.None);
  if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("WebGL build failed");
 }
}