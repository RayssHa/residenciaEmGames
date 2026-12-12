using Godot;
using System;

public partial class Knife : Area2D
{
    [Export]
    public AudioStream EnemyHitSound { get; set; }

    [Export]
    public float EnemyHitVolumeDb { get; set; } = -12.0f;

    [Export]
    public bool GirarNoAr { get; set; } = true;

    [Export]
    public float VelocidadeGiro { get; set; } = 18.0f;

    private Sprite2D knifeSprite;
    
    private float maxDistance = 150.0f;
    private float distanceTraveled = 0.0f;

    // Velocidade de lançamento da faca
    private float speed = 500.0f;

    // Direção do lançamento
    private Vector2 direction = Vector2.Right;

    public override void _Ready()
    {
        knifeSprite = GetNodeOrNull<Sprite2D>("KnifeSprite");
    }

    public override void _PhysicsProcess(double delta)
    {
        float movement = speed * (float)delta;

        Position += direction * movement;

        if (GirarNoAr && knifeSprite != null)
        {
            knifeSprite.Rotation += VelocidadeGiro * (float)delta;
        }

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
        // Evitar que a faca atinja o próprio jogador
        if (body is Player)
        {
            return;
        }

        // Verificar se a faca atingiu um inimigo
        if (body is Enemy)
        {
            GD.Print("Inimigo atingido!");
            PlayOneShot(EnemyHitSound, EnemyHitVolumeDb);

            // Remover o inimigo da cena
            body.QueueFree();

            // Remover a faca da cena
            QueueFree();

            return;
        }

        // Se atingir outro objeto, remover somente a faca
        GD.Print("A faca atingiu: " + body.Name);
        QueueFree();
    }

    private void PlayOneShot(AudioStream stream, float volumeDb)
    {
        if (stream == null)
        {
            return;
        }

        var sfx = new AudioStreamPlayer
        {
            Stream = stream,
            VolumeDb = volumeDb
        };
        GetTree().CurrentScene.AddChild(sfx);
        sfx.Finished += sfx.QueueFree;
        sfx.Play();
    }
}