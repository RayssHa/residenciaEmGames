using Godot;
using System;

public partial class CameraController : Camera2D
{
	// quanto a camera olha pra frente quando o player anda
	[Export]
	public float distanciaFrente = 80.0f;

	// velocidade que a camera se mexe (maior = mais rapido)
	[Export]
	public float velocidade = 3.0f;

	// guarda o player pra gente saber o quanto ele ta se movendo
	private CharacterBody2D player;

	public override void _Ready()
	{
		// a camera é filha do player, entao o "pai" dela é o player
		player = GetParent<CharacterBody2D>();

		// deixa a camera suave, sem ficar seca e travada
		PositionSmoothingEnabled = true;
		PositionSmoothingSpeed = 6.0f;

		// faz a camera atualizar junto com a fisica do player (evita tremer)
		ProcessCallback = Camera2DProcessCallback.Physics;
	}

	public override void _PhysicsProcess(double delta)
	{
		// onde a camera quer ir na horizontal
		float alvoX = 0;

		if (player.Velocity.X > 0)
		{
			// player indo pra direita
			alvoX = distanciaFrente;
		}
		else if (player.Velocity.X < 0)
		{
			// player indo pra esquerda
			alvoX = -distanciaFrente;
		}

		// onde a camera quer ir na vertical
		float alvoY = 0;

		// se o player ta caindo rapido, a camera olha um pouco pra baixo
		if (player.Velocity.Y > 300)
		{
			alvoY = 60;
		}

		Vector2 alvo = new Vector2(alvoX, alvoY);

		// move a camera aos poucos ate o alvo
		Offset = Offset.Lerp(alvo, velocidade * (float)delta);
	}
}
