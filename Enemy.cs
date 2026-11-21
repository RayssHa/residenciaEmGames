using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	//velocidade horizontal do inimigo
	public const float Speed = 80.0f;

	//distância horizontal do inimigo,meio que a distância que o inimigo vai patrulhar
	[Export]
	public float PatrolDistance { get; set; } = 100.0f;

	// Gravidade do projeto
    private float gravity = ProjectSettings
        .GetSetting("physics/2d/default_gravity")
        .AsSingle();
		
	// Guarda a posição inicial do inimigo
    private float startX;

    // Define a direção inicial do movimento
    private int direction = 1;

	//Alerta
	private Label alertLabel;

	private Area2D visionArea;

	public override void _Ready()
    {
        startX = GlobalPosition.X;

		alertLabel = GetNode<Label>("AlertLabel");
    	alertLabel.Visible = false;

		visionArea = GetNode<Area2D>("VisionArea");
    }
	public override void _PhysicsProcess(double delta)
	{
		
		// Add the gravity.
		if (!IsOnFloor())
		{
			Velocity = new Vector2(Velocity.X,Velocity.Y + gravity * (float)delta);
		}

		// Verificar se chegou ao limite direito
        if (GlobalPosition.X >= startX + PatrolDistance)
        {
            direction = -1;
        }

        // Verificar se chegou ao limite esquerdo
        if (GlobalPosition.X <= startX - PatrolDistance)
        {
            direction = 1;
        }
		visionArea.Scale = new Vector2(direction, 1);

		// // Handle Jump.
		// if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		// {
		// 	velocity.Y = JumpVelocity;
		// }

		// // Get the input direction and handle the movement/deceleration.
		// // As good practice, you should replace UI actions with custom gameplay actions.
		// Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		// if (direction != Vector2.Zero)
		// {
		// 	velocity.X = direction.X * Speed;
		// }
		// else
		// {
		// 	velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		// }

		// Movimentar o inimigo horizontalmente
        Velocity = new Vector2(direction * Speed,Velocity.Y);
		
		MoveAndSlide();
		if (IsOnWall())
		{
			direction = GetWallNormal().X > 0 ? 1 : -1;
		}
	}
	//Metodo para inimigo Detectando o player
	private void _on_vision_area_body_entered(Node2D body)
	{
		if (body is Player)
		{
			GD.Print("Jogador detectado!");
			alertLabel.Visible = true;
		}
	}

	//Metodo para inimigo Detectando o player saiu do campo de detecção
	private void _on_vision_area_body_exited(Node2D body)
	{
    if (body is Player)
    {
        GD.Print("Jogador saiu do campo de visão!");

        alertLabel.Visible = false;
    }
	}
}
