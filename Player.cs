using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	[Export]
	public PackedScene knifeScene { get; set; }
	private Marker2D KnifeSpawn;
	private AnimatedSprite2D playerSprite;
	private float knifeSpawnOffsetX;
	private AudioStreamPlayer sfxPulo;
	private AudioStreamPlayer sfxPassos;
	private AudioStreamPlayer sfxFaca;
	private Sprite2D alertIcon;
	private float alertIconBaseY;
	private readonly HashSet<ulong> alertSources = new HashSet<ulong>();
	private float throwAnimTimer = 0.0f;
	private const float ThrowAnimDuration = 0.18f;

	//velocidade horizontal
	public const float Speed = 300.0f;
	//forca do pulo--verificar com a equipe se está ok
	public const float JumpVelocity = -400.0f;
	//Movimenyto do player no pipe
	private bool isDescendingPipe = false;
	private const float PipeSpeed = 250.0f;

	// Gravidade do projeto
	private float gravity = ProjectSettings
		.GetSetting("physics/2d/default_gravity")
		.AsSingle();

	private bool isFacingLeft = false;	

	public override void _Ready()
	{
		KnifeSpawn = GetNode<Marker2D>("KnifeSpawn");
		playerSprite = GetNode<AnimatedSprite2D>("PlayerSprite");
		playerSprite.Play("idle");
		knifeSpawnOffsetX = Mathf.Abs(KnifeSpawn.Position.X);
		sfxPulo = GetNode<AudioStreamPlayer>("sfx_pulo");
		sfxPassos = GetNode<AudioStreamPlayer>("sfx_passos");
		sfxFaca = GetNode<AudioStreamPlayer>("sfx_faca");
		alertIcon = GetNodeOrNull<Sprite2D>("AlertIcon");
		if (alertIcon != null)
		{
			alertIconBaseY = alertIcon.Position.Y;
			alertIcon.Visible = false;
		}
		CallDeferred(nameof(ApplySpawnPoint));
	}

	public void SetAlertFromEnemy(ulong enemyId, bool active)
	{
		if (active)
		{
			alertSources.Add(enemyId);
		}
		else
		{
			alertSources.Remove(enemyId);
		}

		if (alertIcon != null)
		{
			alertIcon.Visible = alertSources.Count > 0;
		}
	}

	private void ApplySpawnPoint()
	{
		if (string.IsNullOrEmpty(Door.NextSpawnPoint))
		{
			return;
		}

		Node2D spawnNode = GetTree().CurrentScene?.FindChild(Door.NextSpawnPoint, true, false) as Node2D;
		if (spawnNode != null)
		{
			GlobalPosition = spawnNode.GlobalPosition;
		}

		Door.NextSpawnPoint = null;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (throwAnimTimer > 0.0f)
		{
			throwAnimTimer -= (float)delta;
		}

		if (alertIcon != null && alertIcon.Visible)
		{
			alertIcon.Position = new Vector2(
				alertIcon.Position.X,
				alertIconBaseY + Mathf.Sin(Time.GetTicksMsec() * 0.012f) * 2.5f
			);
		}

		float direction = Input.GetAxis("move_left", "move_right");

		if(isDescendingPipe){
			
			Velocity = new Vector2(Velocity.X, 100.0f);
		}

		// Add the gravity.
		if (!IsOnFloor())
		{
			Velocity = new Vector2(Velocity.X, Velocity.Y + gravity * (float)delta);
		}

		// Handle Jump.Executa pulo quando estiver no chão
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
				Velocity = new Vector2(Velocity.X,JumpVelocity);
				sfxPulo.Play();
		}

		if (direction < 0)
		{
			isFacingLeft = true;
			playerSprite.FlipH = true;
			KnifeSpawn.Position = new Vector2(-knifeSpawnOffsetX, KnifeSpawn.Position.Y);
		}
		else if (direction > 0)
		{
			isFacingLeft = false;
			playerSprite.FlipH = false;
			KnifeSpawn.Position = new Vector2(knifeSpawnOffsetX, KnifeSpawn.Position.Y);
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		//Captura os movimentos horizontal
		
		Velocity = new Vector2(direction * Speed,Velocity.Y);
		//movimenta o personagem considerando as colisões
		MoveAndSlide();
		UpdateAnimation(direction);

		if (Input.IsActionJustPressed("throw_knife"))
		{
			ThrowKnife();
		}
		
		if (isDescendingPipe && IsOnFloor())
		{
			isDescendingPipe = false;
			GD.Print("Jogador terminou a descida!");
		}
	}

	private void UpdateAnimation(float direction)
	{
		string animName;

		if (throwAnimTimer > 0.0f)
		{
			animName = "knife_throw";
		}
		else if (!IsOnFloor())
		{
			animName = "jump";
		}
		else if (Mathf.Abs(direction) > 0.01f)
		{
			animName = "walk";
		}
		else
		{
			animName = "idle";
		}

		if (playerSprite.Animation != animName || !playerSprite.IsPlaying())
		{
			playerSprite.Play(animName);
		}

		if (IsOnFloor() && Mathf.Abs(direction) > 0.01f)
		{
			if (!sfxPassos.Playing)
			{
				sfxPassos.Play();
			}
		}
		else if (sfxPassos.Playing)
		{
			sfxPassos.Stop();
		}
	}

	private void _on_pipe_area_body_entered(Node2D body)
	{
		if (body is Player)
		{
			isDescendingPipe = true;
			GD.Print("Jogador entrou no cano!");
		}
	}

	private void ThrowKnife()
	{
		if (knifeScene == null)
		{
			GD.Print("Cena da faca não foi configurada!");
			return;
		}

		Knife knife = knifeScene.Instantiate<Knife>();

		GetTree().CurrentScene.AddChild(knife);

		knife.GlobalPosition = KnifeSpawn.GlobalPosition;

		float direction = 1;

		if (isFacingLeft)
		{
			direction = -1;
		}

		knife.SetDirection(direction);
		sfxFaca.Play();
		throwAnimTimer = ThrowAnimDuration;
		playerSprite.Play("knife_throw");

		GD.Print("Faca lançada!");
	}

	
}
