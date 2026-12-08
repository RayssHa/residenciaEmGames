using Godot;
using System;

public partial class Switch : Node2D
{
    private AudioStreamPlayer somAlavanca;
    private bool playerNearby = false;
    private bool isActivated = false;

    private ColorRect switchVisual;

    [Export]
    public NodePath Laser1Path { get; set; }

    [Export]
    public NodePath Laser2Path { get; set; }

    private Laser laser1;
    private Laser laser2;

    public override void _Ready()
    {
        switchVisual = GetNode<ColorRect>("SwitchVisual");
        laser1 = GetNode<Laser>(Laser1Path);
        laser2 = GetNode<Laser>(Laser2Path);
        somAlavanca = GetNode<AudioStreamPlayer>(
            "somAlavanca"
        );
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

        somAlavanca.Play();

        laser1.Desativar();
        laser2.Desativar();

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