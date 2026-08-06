using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public partial class RangeWeapon : WeaponData
{
	[Export] public float Speed_Bullet {get; set; } = 0.0f;
	[Export] public int Amount_Bullet {get; set; } = 0;
	[Export] public float Spread_Bullet {get; set; }= 0.0f;
	[Export] public float Max_Bullet_Travel_Distance {get; set; } = 0.0f;
	[Export] public bool Is_Piercing {get; set;} = false;
	[Export] public int Magazine_Ammo {get; set; } = 0;
	[Export] public float Reload_Time {get; set; }= 0.0f;
}
