using UnityEngine;
namespace LaurinhaPlay {
 public class TouchAdventure:MonoBehaviour {
 public AdventureCore adventure; public Camera view; public LayerMask interactiveLayers;
 public void Tap(Vector2 screen){
 if(!adventure||!view)return;
 Ray ray=view.ScreenPointToRay(screen);
 if(Mathf.Abs(ray.direction.z)<.0001f)return;
 Vector3 point=ray.origin+ray.direction*(-ray.origin.z/ray.direction.z);
 var hit=Physics2D.OverlapPoint(point,interactiveLayers);
 if(hit){var objective=hit.GetComponent<AdventureObjective>();if(objective&&adventure.Collect(objective))return;}
 adventure.MoveTo(point);
 }
 public void MagicNear(Magic power){
 if(!adventure||!adventure.lumi)return;
 foreach(var hit in Physics2D.OverlapCircleAll(adventure.lumi.position,1.4f,interactiveLayers)){
 var objective=hit.GetComponent<AdventureObjective>();if(objective&&adventure.Cast(objective,power))return;}
 }
 }
}