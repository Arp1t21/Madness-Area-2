using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public partial class RangeWeapon : WeaponData
{
	[Export] public float Speed_Bullet = 0.0f;
	[Export] public int Amount_Bullet = 1;
	[Export] public float Spread_Bullet = 0.0f;
	[Export] public float Max_Bullet_Travel_Distance = 0.0f;
	[Export] public bool Is_Piercing = false;
	[Export] public int Magazine_Ammo = 0;
	[Export] public float Reload_Time = 0.0f;
}
