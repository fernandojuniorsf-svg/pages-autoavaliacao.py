using UnityEngine;
namespace LaurinhaPlay {
 public enum ObjectiveKind { Star, Flower }
 public class AdventureObjective:MonoBehaviour {
 public string objectiveId; public ObjectiveKind kind; public Magic required=Magic.Carinho;
 public bool completed; public SpriteRenderer visual; public Sprite awakened;
 public void Complete(){if(completed)return;completed=true;if(kind==ObjectiveKind.Star){gameObject.SetActive(false);return;}if(visual&&awakened)visual.sprite=awakened;}
 }
}