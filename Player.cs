using Godot;
using System;

public partial class Player : CharacterBody2D
{
	//velocidade horizontal
	public const float Speed = 300.0f;
	//forca do pulo--verificar com a equipe se está ok
	public const float JumpVelocity = -400.0f;
	//Movimenyto do player no pipe
	private bool isDescendingPipe = false;

    // Gravidade do projeto
    private float gravity = ProjectSettings
        .GetSetting("physics/2d/default_gravity")
        .AsSingle();

	public override void _PhysicsProcess(double delta)
	{
		if(isDescendingPipe){
			Velocity=new Vector2(Velocity.X,250.0f);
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
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		//Captura os movimentos horizontal
		float direction = Input.GetAxis("move_left", "move_right");

		Velocity = new Vector2(direction * Speed,Velocity.Y);
		//movimenta o personagem considerando as colisões
		MoveAndSlide();
		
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

	
}
