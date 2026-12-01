using System;
using UnityEngine;
namespace LaurinhaPlay {
 [Serializable] public class Outfit {public string id;public Sprite dress, shoes, accessory;public bool approved;}
 public class Wardrobe:MonoBehaviour {
 public SpriteRenderer dressLayer, shoeLayer, accessoryLayer;
 public Outfit[] catalog; public AdventureCore adventure;
 public bool Equip(string id){
 if(catalog==null)return false;
 foreach(var outfit in catalog){if(outfit==null||!outfit.approved||outfit.id!=id)continue;
 if(!dressLayer||!outfit.dress)return false;
 dressLayer.sprite=outfit.dress;if(shoeLayer)shoeLayer.sprite=outfit.shoes;if(accessoryLayer)accessoryLayer.sprite=outfit.accessory;
 if(adventure){adventure.progress.outfit=id;adventure.Save();}return true;}
 return false;
 }
 }
}