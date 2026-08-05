using Godot;
using System;
namespace MadnessDungeon;

public partial class PlayerData : EntityData
{
	[ExportGroup("Base Stats")] 
	[Export] public float Health_Regen = 0.0f;
	[Export] public float Max_Mana = 0.0f;
	[Export] public float Mana_Regen = 0.0f;
	
}
