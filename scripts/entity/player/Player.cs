using Godot;
using System;
namespace MadnessDungeon;

public partial class Player : CharacterBody2D
{
	[Export] public PlayerData Data {get; set; }
	
	public override void _PhysicsProcess(double delta) {
		if (Data == null) return;
		
		Vector2 inputDirection = Input.GetVector("right", "left", "up", "down");
		Vector2 targetVelocity = inputDirection * Data.Walk_Speed;
		MoveAndSlide();
	}
}
