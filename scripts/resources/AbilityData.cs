using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public partial class AbilityData : Resource
{
	[Export] public string Ability_Name = "name";
	
	[ExportGroup("Base Stats")]
	[Export] public float Ability_Damage = 0.0f;
	[Export] public float Ability_Mana_Cost = 0.0f;
	
	[ExportGroup("Visual")]
	[Export] public PackedScene Ability_Animation;
}
