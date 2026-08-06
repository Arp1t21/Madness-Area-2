using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public abstract partial class WeaponData : Resource {
	[Export] public string Weapon_Name {get; set; } = "weapon name";
	[Export] public int Damage {get; set; } = 1;
	[Export] public float Attack_Cooldowm {get; set; } = 1.0f;
	[Export] public float Recoil {get; set; } = 0.0f;
	[Export] public float Attack_Slowdown {get; set; } = 1.0f;
	[Export] public float Attack_Pre_Delay {get; set; } = 0.0f;
	[Export] public int Mana_Cost {get; set; } = 0;
	
	[ExportGroup("Visual")]
	[Export] public PackedScene AnimationWeapon {get; set; }
} 
