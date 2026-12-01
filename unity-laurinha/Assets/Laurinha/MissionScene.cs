using UnityEngine;
using System.Collections.Generic;
namespace LaurinhaPlay {
 public class MissionScene:MonoBehaviour {
 public AdventureCore core; public TouchAdventure touch;
 public AdventureObjective[] objectives;
 public Sprite officialLaurinha, approvedLumi, approvedBackground;
 public SpriteRenderer girlRenderer, lumiRenderer, backgroundRenderer;
 public bool ready;
 void Start(){
 ready=core&&touch&&girlRenderer&&lumiRenderer&&backgroundRenderer&&officialLaurinha&&approvedLumi&&approvedBackground;
 if(!ready){Debug.LogError("LK: missing approved art or scene references");return;}
 girlRenderer.sprite=officialLaurinha;lumiRenderer.sprite=approvedLumi;backgroundRenderer.sprite=approvedBackground;
 core.Load();if(core.progress.completedIds!=null)foreach(var item in objectives)if(item&&core.progress.completedIds.Contains(item.objectiveId))item.Complete();
 }
 public void Tap(Vector2 screen){if(ready)touch.Tap(screen);}
 public void ChooseLumi(bool value){if(ready)core.SelectLumi(value);}
 public void CastCarinho(){if(ready)touch.MagicNear(Magic.Carinho);}
 public void CastCalma(){if(ready)touch.MagicNear(Magic.Calma);}
 public void CastConfianca(){if(ready)touch.MagicNear(Magic.Confianca);}
 public void CastCuriosidade(){if(ready)touch.MagicNear(Magic.Curiosidade);}
 public void Pause(bool value){if(ready){core.Stop();core.enabled=!value;touch.enabled=!value;}}
 }
}