using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export]
	public PackedScene knifeScene { get; set; }
	private Marker2D KnifeSpawn;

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

	private AudioStreamPlayer somPulo;
    private AudioStreamPlayer somFaca;
    private AudioStreamPlayer somPassos;

	public override void _Ready()
	{
		KnifeSpawn = GetNode<Marker2D>("KnifeSpawn");
		somPulo = GetNode<AudioStreamPlayer>("somPulo");
		somFaca = GetNode<AudioStreamPlayer>("somFaca");
		somPassos = GetNode<AudioStreamPlayer>("somPassos");
	}	

	public override void _PhysicsProcess(double delta)
	{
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
				somPulo.Play();
		}

		if (direction < 0)
		{
			isFacingLeft = true;
		}
		else if (direction > 0)
		{
			isFacingLeft = false;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		//Captura os movimentos horizontal
		
		Velocity = new Vector2(direction * Speed,Velocity.Y);
		//movimenta o personagem considerando as colisões
		MoveAndSlide();
		if (IsOnFloor() && direction != 0){
			if (!somPassos.Playing)
			{
				somPassos.Play();
			}
		}
		else{
			if (somPassos.Playing)
			{
				somPassos.Stop();
			}
		}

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
		somFaca.Play();

		GetTree().CurrentScene.AddChild(knife);

		knife.GlobalPosition = KnifeSpawn.GlobalPosition;

		float direction = 1;

		if (isFacingLeft)
		{
			direction = -1;
		}

		knife.SetDirection(direction);

		GD.Print("Faca lançada!");
	}

	
}
