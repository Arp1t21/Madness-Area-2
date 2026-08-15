using Godot;
using System;
namespace MadnessDungeon;

public partial class Player : CharacterBody2D
{
	[Export] public PlayerData Data {get; set; }
	
	[Export] public PackedScene Character_Animation {get; set; }
	
	public float Current_Health {get; private set; }
	
	public override void _Ready() {
		if (Data != null) {
			ApplyBaseSettings(Data);
		} else {
			GD.Print("There is no data resource in player.tscn");
		}
	}
	
	public void ApplyBaseSettings(PlayerData data) {
		Data = data;
		Current_Health = data.Max_Health;
		
		if(data.Character_Animation != null) {
			Character_Animation = data.Character_Animation;
		} else {
			GD.Print("There is no Character_Animation");
		}
	}
	
	public override void _PhysicsProcess(double delta) {
		if (Data == null) return;
		
		Vector2 inputDirection = Input.GetVector("right", "left", "up", "down");
		Vector2 targetVelocity = inputDirection * Data.Walk_Speed;
		MoveAndSlide();
	}
}
