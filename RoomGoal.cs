using Godot;
using System;

public partial class RoomGoal : Area2D
{
	[Export]
	public string PromptText { get; set; } = "[E] Ativar Terminal";

	[Export]
	public string CompletedText { get; set; } = "SALA CONCLUÍDA!";

	[Export(PropertyHint.File, "*.tscn")]
	public string NextScenePath { get; set; } = "";

	[Export]
	public string TargetSpawnPointName { get; set; } = "";

	private bool playerNearby = false;
	private bool isCompleted = false;
	private ColorRect screenVisual;
	private Label promptLabel;
	private Label statusLabel;

	public override void _Ready()
	{
		screenVisual = GetNode<ColorRect>("PlaceholderScreen");
		promptLabel = GetNode<Label>("PromptLabel");
		statusLabel = GetNode<Label>("StatusLabel");

		promptLabel.Text = PromptText;
		statusLabel.Text = CompletedText;
		promptLabel.Visible = false;
		statusLabel.Visible = false;

		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		if (playerNearby && !isCompleted && Input.IsActionJustPressed("interact"))
		{
			CompleteGoal();
		}
	}

	private void CompleteGoal()
	{
		isCompleted = true;
		screenVisual.Color = Colors.LimeGreen;
		promptLabel.Visible = false;
		statusLabel.Visible = true;
		GD.Print("Objetivo da sala concluído!");

		if (!string.IsNullOrEmpty(NextScenePath))
		{
			Door.NextSpawnPoint = string.IsNullOrEmpty(TargetSpawnPointName) ? null : TargetSpawnPointName;
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, NextScenePath);
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player && !isCompleted)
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
