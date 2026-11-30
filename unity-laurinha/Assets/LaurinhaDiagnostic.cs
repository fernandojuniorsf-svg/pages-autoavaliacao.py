using UnityEngine;
public class LaurinhaDiagnostic : MonoBehaviour {
 int taps;
 void OnGUI(){
  var s=new GUIStyle(GUI.skin.label);s.fontSize=24;s.alignment=TextAnchor.MiddleCenter;s.normal.textColor=Color.white;
  GUI.Label(new Rect(0,Screen.height*.24f,Screen.width,70),"LAURINHA PLAY - UNITY",s);
  GUI.Label(new Rect(0,Screen.height*.38f,Screen.width,70),"Teste de compilacao e toque",s);
  if(GUI.Button(new Rect(Screen.width*.25f,Screen.height*.55f,Screen.width*.5f,64),"Toque: "+taps))taps++;
 }
}