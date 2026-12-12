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

	[Export]
	public float AlertFillSpeedFar { get; set; } = 0.45f;

	[Export]
	public float AlertFillSpeedClose { get; set; } = 1.6f;

	[Export]
	public float AlertDecaySpeed { get; set; } = 0.65f;

	[Export]
	public float InstantDangerDistance { get; set; } = 55.0f;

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
	private AnimatedSprite2D enemySprite;
	private Node2D alertContainer;
	private Sprite2D alertIcon;
	private ColorRect alertBarFill;
	private float alertIconBaseY;
	private Player detectedPlayer;
	private bool playerInWarning = false;
	private bool playerInVision = false;
	private float alertProgress = 0.0f;
	private const float AlertBarMaxWidth = 38.0f;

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

		alertContainer = GetNodeOrNull<Node2D>("AlertContainer");
		alertIcon = GetNodeOrNull<Sprite2D>("AlertContainer/AlertIcon");
		alertBarFill = GetNodeOrNull<ColorRect>("AlertContainer/AlertBarFill");
		if (alertIcon != null)
		{
			alertIconBaseY = alertIcon.Position.Y;
		}
		if (alertContainer != null)
		{
			alertContainer.Visible = false;
		}

		enemySprite = GetNode<AnimatedSprite2D>("EnemySprite");
		UpdateAnimation(false);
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
			UpdateAlert(delta);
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
		UpdateAlert(delta);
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
		if (body is Player player)
		{
			GD.Print("Jogador detectado!");
			detectedPlayer = player;
			playerInVision = true;
		}
	}

	//Metodo para inimigo Detectando o player saiu do campo de detecção
	private void _on_vision_area_body_exited(Node2D body)
	{
		if (body is Player)
		{
			GD.Print("Jogador saiu do campo de visão!");
			playerInVision = false;
		}
	}

	private void OnWarningAreaBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			detectedPlayer = player;
			playerInWarning = true;
		}
	}

	private void OnWarningAreaBodyExited(Node2D body)
	{
		if (body is Player)
		{
			playerInWarning = false;
		}
	}

	private bool HasLineOfSight(Player player)
	{
		var spaceState = GetWorld2D().DirectSpaceState;
		Vector2 origin = GlobalPosition + new Vector2(0, -4);
		Vector2 target = player.GlobalPosition + new Vector2(0, 4);

		var query = PhysicsRayQueryParameters2D.Create(origin, target);
		query.CollisionMask = 2;
		query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

		var result = spaceState.IntersectRay(query);
		return result.Count == 0;
	}

	private void UpdateAlert(double delta)
	{
		bool canSeePlayer = (playerInWarning || playerInVision)
			&& detectedPlayer != null
			&& IsInstanceValid(detectedPlayer)
			&& HasLineOfSight(detectedPlayer);

		if (canSeePlayer)
		{
			float dist = GlobalPosition.DistanceTo(detectedPlayer.GlobalPosition);
			float proximity = 1.0f - Mathf.Clamp(
				(dist - InstantDangerDistance) / (235.0f - InstantDangerDistance),
				0.0f,
				1.0f
			);

			if (playerInVision)
			{
				proximity = Mathf.Max(proximity, 0.55f);
			}

			float fillRate = Mathf.Lerp(AlertFillSpeedFar, AlertFillSpeedClose, proximity);
			alertProgress = Mathf.Min(1.0f, alertProgress + fillRate * (float)delta);

			if (alertProgress >= 1.0f && GameOverAoDetectar && !disparouGameOver)
			{
				disparouGameOver = true;
				GameOver.Mostrar();
			}
		}
		else
		{
			alertProgress = Mathf.Max(0.0f, alertProgress - AlertDecaySpeed * (float)delta);
			if (!playerInWarning && !playerInVision)
			{
				detectedPlayer = null;
			}
		}

		if (alertContainer != null)
		{
			alertContainer.Visible = alertProgress > 0.001f;

			if (alertContainer.Visible)
			{
				if (alertBarFill != null)
				{
					alertBarFill.OffsetRight = -19.0f + (AlertBarMaxWidth * alertProgress);
					Color barColor = new Color(1.0f, 0.9f, 0.15f).Lerp(
						new Color(1.0f, 0.15f, 0.15f),
						alertProgress
					);
					alertBarFill.Color = barColor;

					if (alertIcon != null)
					{
						alertIcon.Modulate = barColor;
					}
				}

				if (alertIcon != null)
				{
					alertIcon.Position = new Vector2(
						alertIcon.Position.X,
						alertIconBaseY + Mathf.Sin(Time.GetTicksMsec() * 0.015f) * 2.0f
					);
				}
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
