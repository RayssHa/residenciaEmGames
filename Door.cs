using Godot;
using System;

public partial class Door : Area2D
{
	public static string NextSpawnPoint { get; set; } = null;

	[Export(PropertyHint.File, "*.tscn")]
	public string TargetScenePath { get; set; } = "";

	[Export]
	public string TargetSpawnPointName { get; set; } = "";

	[Export]
	public string PromptText { get; set; } = "[E]";

	private bool playerNearby = false;
	private bool isTransitioning = false;
	private Label promptLabel;

	public override void _Ready()
	{
		promptLabel = GetNode<Label>("PromptLabel");
		promptLabel.Text = PromptText;
		promptLabel.Visible = false;

		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		if (playerNearby && !isTransitioning && Input.IsActionJustPressed("interact"))
		{
			EnterDoor();
		}
	}

	private void EnterDoor()
	{
		if (string.IsNullOrEmpty(TargetScenePath))
		{
			GD.PrintErr("Door: TargetScenePath is empty!");
			return;
		}

		isTransitioning = true;
		NextSpawnPoint = string.IsNullOrEmpty(TargetSpawnPointName) ? null : TargetSpawnPointName;
		GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, TargetScenePath);
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player)
		{
			playerNearby = true;
			promptLabel.Visible = true;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			playerNearby = false;
			promptLabel.Visible = false;
		}
	}
}
