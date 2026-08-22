using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public abstract partial class EntityData : Resource {
	[Export] public string Name {get; set; } = "Name";
	
	[ExportGroup("Base Stats")]
	[Export] public float Max_Health {get; set; } = 0.0f;
	[Export] public float Health_Regen {get; set; } = 0.0f;
	[Export] public float Walk_Speed {get; set; } = 0.0f;
	[Export] public float Run_Speed {get; set; } = 0.0f;
	
	[ExportGroup("Transfer")]
	[Export] public PackedScene Character_Scene {get; set; }
	
	[ExportGroup("Resistances")]
	[Export] public float Bullet_Resistance {get; set; } = 0.0f;
	[Export] public float Melee_Resistance {get; set; } = 0.0f;
	[Export] public float Effect_Resistance {get; set; } = 0.0f;
	
	
	
}
