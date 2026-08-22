using Godot;
using System;
namespace MadnessDungeon;

public partial class Main : Node2D
{
	public override void _Ready() {
		DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
	}
}
