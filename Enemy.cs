using Godot;
using System;
using System.Collections.Generic;

public enum EnemyVariant
{
	Inimigo1 = 1,
	Inimigo2 = 2,
	Inimigo3Turret = 3
}

public partial class Enemy : CharacterBody2D
{
	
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

	//distância horizontal do inimigo,meio que a distância que o inimigo vai patrulhar
	[Export]
	public float PatrolDistance { get; set; } = 100.0f;

	[Export]
	public EnemyVariant Variant { get; set; } = EnemyVariant.Inimigo1;

	[Export]
	public int InitialDirection { get; set; } = 1;

	[Export]
	public bool GameOverAoDetectar { get; set; } = true;

	private bool disparouGameOver = false;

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
	private Area2D warningArea;
	private Player trackedAlertPlayer;
	private AnimatedSprite2D enemySprite;

	public override void _Ready()
    {
        startX = GlobalPosition.X;
		direction = InitialDirection < 0 ? -1 : 1;

		alertLabel = GetNode<Label>("AlertLabel");
    	alertLabel.Visible = false;

		visionArea = GetNode<Area2D>("VisionArea");
		visionVisual = GetNode<Polygon2D>(
			"VisionArea/VisionVisual"
		);
		visionVisual.Visible = false;

		warningArea = GetNodeOrNull<Area2D>("VisionArea/WarningArea");
		if (warningArea != null)
		{
			warningArea.BodyEntered += OnWarningAreaBodyEntered;
			warningArea.BodyExited += OnWarningAreaBodyExited;
		}

		enemySprite = GetNode<AnimatedSprite2D>("EnemySprite");
		UpdateAnimation(false);
    }

	public override void _ExitTree()
	{
		if (trackedAlertPlayer != null && IsInstanceValid(trackedAlertPlayer))
		{
			trackedAlertPlayer.SetAlertFromEnemy(GetInstanceId(), false);
		}
		trackedAlertPlayer = null;
	}
	public override void _PhysicsProcess(double delta)
	{
		
		// Add the gravity.
		if (!IsOnFloor())
		{
			Velocity = new Vector2(Velocity.X,Velocity.Y + gravity * (float)delta);
		}

		if (Variant == EnemyVariant.Inimigo3Turret || PatrolDistance <= 0.0f)
		{
			visionArea.Scale = new Vector2(direction, 1);
			Velocity = new Vector2(0, Velocity.Y);
			MoveAndSlide();
			if (visionVisual.Visible)
			{
				UpdateVisionVisual();
			}
			UpdateAnimation(false);
			return;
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
		if (visionVisual.Visible)
		{
			UpdateVisionVisual();
		}
		if (IsOnWall())
		{
			direction = GetWallNormal().X > 0 ? 1 : -1;
		}
		UpdateAnimation(true);
	}

	private void UpdateAnimation(bool isMoving)
	{
		enemySprite.FlipH = direction > 0;

		string animName;
		if (Variant == EnemyVariant.Inimigo3Turret)
		{
			animName = "inimigo3_idle";
		}
		else
		{
			string prefix = Variant == EnemyVariant.Inimigo2 ? "inimigo2" : "inimigo1";
			animName = isMoving ? $"{prefix}_walk" : $"{prefix}_idle";
		}

		if (enemySprite.Animation != animName || !enemySprite.IsPlaying())
		{
			enemySprite.Play(animName);
		}
	}
	//Metodo para inimigo Detectando o player
	private void _on_vision_area_body_entered(Node2D body)
	{
		if (body is Player)
		{
			GD.Print("Jogador detectado!");
			alertLabel.Visible = true;

			if (GameOverAoDetectar && !disparouGameOver)
			{
				disparouGameOver = true;
				GetTree().CreateTimer(0.35).Timeout += () =>
				{
					if (IsInstanceValid(this))
					{
						GameOver.Mostrar();
					}
				};
			}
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

	private void OnWarningAreaBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			trackedAlertPlayer = player;
			player.SetAlertFromEnemy(GetInstanceId(), true);
		}
	}

	private void OnWarningAreaBodyExited(Node2D body)
	{
		if (body is Player player)
		{
			player.SetAlertFromEnemy(GetInstanceId(), false);
			if (trackedAlertPlayer == player)
			{
				trackedAlertPlayer = null;
			}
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
}
