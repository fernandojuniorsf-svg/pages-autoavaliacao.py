using System;
using UnityEngine;
namespace LaurinhaPlay {
 public enum LumiFamily { Coracao, Vida, Poder, Mente }
 public enum Magic { Carinho, Calma, Confianca, Curiosidade }
 [Serializable] public class Progress {
 public int stars, flowers; public bool crown; public string outfit="LK-001-original";
 public string lumi="LM-002"; public int experience; public System.Collections.Generic.List<string> completedIds=new System.Collections.Generic.List<string>();
 }
 public class AdventureCore : MonoBehaviour {
 public Transform laurinha, lumi; public Camera worldCamera;
 public float speed=3f; public bool controlLumi;
 public Progress progress=new Progress();
 public event Action Changed;
 Vector3 target; bool moving;
 public void SelectLumi(bool selected){controlLumi=selected; moving=false; Changed?.Invoke();}
 public void MoveTo(Vector3 point){point.z=0;target=point;moving=true;}
 public void Stop(){moving=false;}
 void Update(){
 if(!laurinha||!lumi)return;
 Transform active=controlLumi?lumi:laurinha, other=controlLumi?laurinha:lumi;
 if(moving){active.position=Vector3.MoveTowards(active.position,target,speed*Time.deltaTime);if(Vector3.Distance(active.position,target)<.02f)moving=false;}
 if(Vector3.Distance(other.position,active.position)>1.25f)other.position=Vector3.MoveTowards(other.position,active.position, speed*.75f*Time.deltaTime);
 }
 public bool Collect(AdventureObjective item){
 if(!item||item.completed||controlLumi||!laurinha||item.kind!=ObjectiveKind.Star||Vector3.Distance(laurinha.position,item.transform.position)>1.1f)return false;
 item.Complete();Record(item);progress.stars++;Finish();return true;
 }
 public bool Cast(AdventureObjective item,Magic power){
 if(!item||item.completed||!controlLumi||!lumi||item.kind!=ObjectiveKind.Flower||power!=item.required||Vector3.Distance(lumi.position,item.transform.position)>1.4f)return false;
 item.Complete();Record(item);progress.flowers++;progress.experience+=10;Finish();return true;
 }
 void Record(AdventureObjective item){if(progress.completedIds==null)progress.completedIds=new System.Collections.Generic.List<string>();if(!progress.completedIds.Contains(item.objectiveId))progress.completedIds.Add(item.objectiveId);}
 public void ResetMission(){progress.stars=0;progress.flowers=0;progress.crown=false;progress.completedIds=new System.Collections.Generic.List<string>();Save();Changed?.Invoke();}
 void Finish(){if(progress.stars>=5&&progress.flowers>=3)progress.crown=true;Save();Changed?.Invoke();}
 public void Save(){PlayerPrefs.SetString("LK.Progress.V1",JsonUtility.ToJson(progress));PlayerPrefs.Save();}
 public void Load(){if(PlayerPrefs.HasKey("LK.Progress.V1")){var p=JsonUtility.FromJson<Progress>(PlayerPrefs.GetString("LK.Progress.V1"));if(p!=null)progress=p;}Changed?.Invoke();}
 }
}