using Godot;
using System;
namespace MadnessDungeon;

[GlobalClass]
public partial class PlayerData : EntityData
{
	[ExportGroup("Base Stats")] 
	[Export] public float Max_Mana {get; set; }= 0.0f;
	[Export] public float Mana_Regen {get; set; }= 0.0f;
	
}
