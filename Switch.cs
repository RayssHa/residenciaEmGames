using Godot;
using System;

public partial class Switch : Node2D
{
    private bool playerNearby = false;
    private bool isActivated = false;

    private ColorRect switchVisual;

    [Export]
    public NodePath Laser1Path { get; set; }

    [Export]
    public NodePath Laser2Path { get; set; }

    private Laser laser1;
    private Laser laser2;
    private AudioStreamPlayer sfxAlavanca;

    public override void _Ready()
    {
        switchVisual = GetNode<ColorRect>("SwitchVisual");
        if (Laser1Path != null && !Laser1Path.IsEmpty)
        {
            laser1 = GetNodeOrNull<Laser>(Laser1Path);
        }
        if (Laser2Path != null && !Laser2Path.IsEmpty)
        {
            laser2 = GetNodeOrNull<Laser>(Laser2Path);
        }
        sfxAlavanca = GetNodeOrNull<AudioStreamPlayer>("sfx_alavanca");
    }

    public override void _Process(double delta)
    {
        if (playerNearby &&
            !isActivated &&
            Input.IsActionJustPressed("interact"))
        {
            ActivateSwitch();
        }
    }

    private void ActivateSwitch()
    {
        isActivated = true;

        switchVisual.Color = Colors.LimeGreen;

        laser1?.Desativar();
        laser2?.Desativar();
        sfxAlavanca?.Play();

        GD.Print("Interruptor ativado!");
    }

    private void _on_interaction_area_body_entered(Node2D body)
    {
        if (body is Player)
        {
            playerNearby = true;
            GD.Print("Jogador próximo ao interruptor!");
        }
    }

    private void _on_interaction_area_body_exited(Node2D body)
    {
        if (body is Player)
        {
            playerNearby = false;
            GD.Print("Jogador se afastou do interruptor!");
        }
    }
}