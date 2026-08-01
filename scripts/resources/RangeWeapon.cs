using Godot;
using System;
namespace WaeponData.Resources;

[GlobalClass]
public partial class RangeWeapon : WeaponData
{
	[Export] public float Speed_Bullet = 0.0;
	[Export] public int Amount_Bullet = 1;
	[Export] public float Spread_Bullet = 0.0;
	[Export] public float Max_Bullet_Travel_Distance = 0.0;
}
