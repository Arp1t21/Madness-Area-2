using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public abstract partial class WeaponData : Resource {
	[Export] public string Weapon_Name = "weapon name";
	[Export] public int Damage = 1;
	[Export] public float Attack_Cooldowm = 1.0f;
	[Export] public float Recoil = 0.0f;
	[Export] public float Attack_Slowdown = 1.0f;
	[Export] public float Attack_Pre_Delay = 0.0f;
	[Export] public int Mana_Cost = 0;
	
	[ExportGroup("Visual")]
	[Export] public PackedScene AnimationWeapon;
} 
