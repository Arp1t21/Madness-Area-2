using Godot;
using System;

namespace WeaponData.Resources;

[GlobalClass]
public abstract partial class WeaponData : Resource {
	[Export] public string Weapon_Name = "weapon name";
	[Export] public int Damage = 1;
	[Export] public float Attack_Cooldowm = 1.0;
	[Export] public float Recoil = 0.0;
	[Export] public float Attack_Slowdown = 1.0;
}
