using UnityEngine;
namespace LaurinhaPlay {
 public class MissionInput:MonoBehaviour {
 public MissionScene mission;
 public bool paused;
 void OnGUI(){
 if(!mission)return;
 float w=Screen.width,h=Screen.height;
 GUI.skin.button.fontSize=Mathf.Clamp((int)(h*.028f),14,30);
 if(!mission.ready){GUI.Label(new Rect(12,12,w-24,60),"Diagnostico: aguardando ativos oficiais da cena.");return;}
 var p=mission.core.progress;
 GUI.Label(new Rect(12,12,w-24,40),"Estrelas: "+p.stars+"/5   Flores: "+p.flowers+"/3");
 if(GUI.Button(new Rect(8,h-68,w*.24f,60),"Laurinha"))mission.ChooseLumi(false);
 if(GUI.Button(new Rect(w*.25f,h-68,w*.24f,60),"Lumi"))mission.ChooseLumi(true);
 if(GUI.Button(new Rect(w*.50f,h-68,w*.24f,60),"Carinho")&&!paused)mission.CastCarinho();
 if(GUI.Button(new Rect(w*.75f,h-68,w*.24f-8,60),paused?"Voltar":"Pausa")){paused=!paused;mission.Pause(paused);}
 var e=Event.current;if(!paused&&e.type==EventType.MouseDown&&e.mousePosition.y>60&&e.mousePosition.y<h-80){mission.Tap(new Vector2(e.mousePosition.x,h-e.mousePosition.y));e.Use();}
 if(p.crown)GUI.Label(new Rect(w*.2f,h*.12f,w*.6f,50),"Missao concluida! Coroa das Estrelas.");
 }
 }
}