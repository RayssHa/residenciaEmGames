using Godot;
using System;

public partial class Laser : Area2D
{
    private CollisionShape2D blockerCollision;

    public override void _Ready()
    {
        blockerCollision = GetNode<CollisionShape2D>(
            "Blocker/CollisionShape2D"
        );

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            GD.Print("Jogador tocou no laser!");
            GameOver.Mostrar();
        }
    }

    public void Desativar()
    {
        Visible = false;
        Monitoring = false;
        blockerCollision.SetDeferred("disabled", true);

        GD.Print("Laser desativado!");
    }
}