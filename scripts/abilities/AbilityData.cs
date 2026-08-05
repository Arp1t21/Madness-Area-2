using Godot;
using System;
namespace MadnessDungeon;

public partial class AbilityData : Resource
{
	[Export] public string Ability_Name = "name";
	
	[ExportGroup("Base Stats")] 
	[Export] public float Ability_Duration = 0.0f;
}
