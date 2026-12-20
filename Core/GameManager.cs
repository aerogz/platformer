using Godot;
using System;

public partial class GameManager : Node
{
	public override void _Ready()
	{
		AddChild(new GodotHotReload.HotReloadRuntime());
	}

	public override void _Process(double delta)
	{
	}
}
