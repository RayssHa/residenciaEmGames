using Godot;
using System;

public partial class Knife : Area2D
{
    
    private float maxDistance = 150.0f;
    private float distanceTraveled = 0.0f;

    // Velocidade de lançamento da faca
    private float speed = 500.0f;

    // Direção do lançamento
    private Vector2 direction = Vector2.Right;

    public override void _PhysicsProcess(double delta)
    {
        float movement = speed * (float)delta;

        Position += direction * movement;

        distanceTraveled += movement;

        if (distanceTraveled >= maxDistance)
        {
            QueueFree();
        }
    }

    public void SetDirection(float newDirection)
    {
        direction = new Vector2(newDirection, 0);

        // Inverte o visual quando lançada para a esquerda
        if (newDirection < 0)
        {
            Scale = new Vector2(-1, 1);
        }
    }

    private void _on_body_entered(Node2D body)
    {
        if (body is Player)
            return;

        if (body is Enemy enemy)
        {
            GD.Print("Faca atingiu o inimigo!");

            enemy.ReceberDano();

            QueueFree();
            return;
        }

        GD.Print("A faca atingiu: " + body.Name);
        QueueFree();
    }
}