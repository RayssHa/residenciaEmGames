using Godot;
using System;
using System.Collections.Generic;

public partial class Enemy : CharacterBody2D
{
	private AudioStreamPlayer somInimigoAtingido;
    private bool foiAtingido = false;
	
	// Desenho do campo de visão
	private Polygon2D visionVisual;

	// Quantidade de raios utilizados
	private const int RayCount = 60;
	// Ângulos do campo de visão
	private const float VisionAngleTop = -17.0f;
	private const float VisionAngleBottom = 10.0f;

	// Alcance máximo da visão
	private const float VisionDistance = 180.0f;
	//velocidade horizontal do inimigo
	public const float Speed = 80.0f;

	private AnimatedSprite2D enemyAnimation;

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
		visionVisual = GetNode<Polygon2D>(
			"VisionArea/VisionVisual"
		);

		somInimigoAtingido = GetNode<AudioStreamPlayer>(
			"somInimigoAtingido"
		);

		somInimigoAtingido.Finished += AoTerminarSom;

		enemyAnimation = GetNode<AnimatedSprite2D>("EnemyAnimation");
		enemyAnimation.Play("default");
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


		// Movimentar o inimigo horizontalmente
        Velocity = new Vector2(direction * Speed,Velocity.Y);
		
		MoveAndSlide();
		// Atualiza a animação conforme o movimento
		if (Mathf.Abs(Velocity.X) > 0.1f)
		{
			if (enemyAnimation.Animation != "walk")
			{
				enemyAnimation.Play("walk");
			}
		}
		else
		{
			if (enemyAnimation.Animation != "default")
			{
				enemyAnimation.Play("default");
			}
		}

		// Inverte o sprite conforme a direção da patrulha
		enemyAnimation.FlipH = direction < 0;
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

	private void UpdateVisionVisual()
	{
		var spaceState = GetWorld2D().DirectSpaceState;

		List<Vector2> points = new List<Vector2>();

		// Posição inicial dos raios
		Vector2 origin = visionArea.GlobalPosition
			+ new Vector2(0, -10);

		// Primeiro ponto do polígono: origem da visão
		points.Add(visionArea.ToLocal(origin));

		// Verificar a direção do inimigo
		float directionX = direction;

		// Calcular os raios
		for (int i = 0; i <= RayCount; i++)
		{
			float progress = (float)i / RayCount;

			float angleDegrees = Mathf.Lerp(
				VisionAngleTop,
				VisionAngleBottom,
				progress
			);

			float angleRadians = Mathf.DegToRad(angleDegrees);

			Vector2 rayDirection = new Vector2(
				Mathf.Cos(angleRadians) * directionX,
				Mathf.Sin(angleRadians)
			);

			Vector2 target = origin
				+ rayDirection * VisionDistance;

			// Criar consulta de colisão
			var query = PhysicsRayQueryParameters2D.Create(
				origin,
				target
			);

			// Considerar as camadas 1 e 2
			query.CollisionMask = 3;

			// Ignorar o próprio inimigo
			query.Exclude = new Godot.Collections.Array<Rid>
			{
				GetRid()
			};

			var result = spaceState.IntersectRay(query);

			Vector2 finalPoint;

			if (result.Count > 0)
			{
				// O raio encontrou um obstáculo
				finalPoint = (Vector2)result["position"];
			}
			else
			{
				// O raio chegou ao alcance máximo
				finalPoint = target;
			}

			// Converter posição global para local
			points.Add(visionArea.ToLocal(finalPoint));
		}

		// Atualizar o polígono visual
		visionVisual.Polygon = points.ToArray();
	}

	public void ReceberDano()
	{
		if (foiAtingido)
			return;

		foiAtingido = true;

		SetPhysicsProcess(false);

		GetNode<CollisionShape2D>(
			"CollisionShape2D"
		).SetDeferred("disabled", true);

		GetNode<Area2D>(
			"VisionArea"
		).SetDeferred("monitoring", false);

		somInimigoAtingido.Play();

		GD.Print("Inimigo atingido!");
	}

	private void AoTerminarSom()
	{
		QueueFree();
	}
}
