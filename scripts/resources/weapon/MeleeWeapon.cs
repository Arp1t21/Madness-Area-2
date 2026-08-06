using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public partial class MeleeWeapon : WeaponData
{
	[Export] public bool Is_Multi_Hit {get; set; }= false;
}
