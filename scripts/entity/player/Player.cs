using Godot;
using System;
namespace MadnessDungeon;

public partial class Player : CharacterBody2D
{
	[Export] public PlayerData Data {get; set; }
	
	private CollisionShape2D _playerCollider;
	private Node2D _visualContainer;
	
	private float Current_Health {get; set; } = 0.0f;
	
	public override void _Ready() {
		
		_playerCollider = GetNode<CollisionShape2D>("HitBox");
		_visualContainer = GetNode<Node2D>("VisualContainer");
		
		if (Data != null) {
			ApplyPlayerData(Data);
		} else {
			GD.Print("There is no data resource in player.tscn");
		}
	}
	
	public void ApplyPlayerData(PlayerData data) {
		Data = data;
		
		if(data.Character_Scene != null) {
			Current_Health = data.Max_Health;
			
			Node2D visualInstance = data.Character_Scene.Instantiate<Node2D>();
			_visualContainer.AddChild(visualInstance);
			
			CollisionShape2D templateCollider = visualInstance.GetNodeOrNull<CollisionShape2D>("ColliderTemplate");
			
			if(templateCollider != null && _playerCollider != null){
				_playerCollider.Shape = templateCollider.Shape;
				_playerCollider.Position = templateCollider.Position;
				_playerCollider.Scale = templateCollider.Scale;
				
				templateCollider.QueueFree();
				
			}
			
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
