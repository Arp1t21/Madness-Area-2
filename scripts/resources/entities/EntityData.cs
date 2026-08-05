using Godot;
using System;
namespace MadnessDungeon;

public abstract partial class EntityData : Resource{
	[Export] public string Name = "Name";
	
	[ExportGroup("Base Stats")]
	[Export] public float Max_Health = 0.0f;
	[Export] public float Health_regen = 0.0f;
	[Export] public float Walk_Speed = 0.0f;
	[Export] public float Run_Speed = 0.0f;
	
	[Export] public PackedScene Character_Animation;
	
	[ExportGroup("Resistances")]
	[Export] public float Bullet_Resistance = 0.0f;
	[Export] public float Melee_Resistance = 0.0f;
	[Export] public float Effect_Resistance = 0.0f;
	
	
}
