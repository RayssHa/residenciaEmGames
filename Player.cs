
using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public PackedScene knifeScene { get; set; }

    private Marker2D KnifeSpawn;

    // Referência à animação do personagem
    private AnimatedSprite2D playerAnimation;

    // Velocidade horizontal
    public const float Speed = 300.0f;

    // Força do pulo
    public const float JumpVelocity = -400.0f;

    // Movimento do player no pipe
    private bool isDescendingPipe = false;
    private const float PipeSpeed = 250.0f;

    // Gravidade do projeto
    private float gravity = ProjectSettings
        .GetSetting("physics/2d/default_gravity")
        .AsSingle();

    private bool isFacingLeft = false;

    // Sons
    private AudioStreamPlayer somPulo;
    private AudioStreamPlayer somFaca;
    private AudioStreamPlayer somPassos;

    public override void _Ready()
    {
        KnifeSpawn = GetNode<Marker2D>("KnifeSpawn");

        playerAnimation = GetNode<AnimatedSprite2D>(
            "PlayerAnimation"
        );

        somPulo = GetNode<AudioStreamPlayer>("somPulo");
        somFaca = GetNode<AudioStreamPlayer>("somFaca");
        somPassos = GetNode<AudioStreamPlayer>("somPassos");

		playerAnimation = GetNode<AnimatedSprite2D>("PlayerAnimation");

        // Começa com o personagem parado.
        playerAnimation.Stop();
        playerAnimation.Frame = 0;
    }

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis(
            "move_left",
            "move_right"
        );

        // Aplicação da gravidade.
        if (!IsOnFloor())
        {
            Velocity = new Vector2(
                Velocity.X,
                Velocity.Y + gravity * (float)delta
            );
        }

        // Pulo.
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            Velocity = new Vector2(
                Velocity.X,
                JumpVelocity
            );

            somPulo.Play();
        }

        // Descendo pelo cano.
        if (isDescendingPipe)
        {
            Velocity = new Vector2(
                Velocity.X,
                PipeSpeed
            );
        }

        // Identifica a direção do personagem.
        if (direction < 0)
        {
            isFacingLeft = true;
        }
        else if (direction > 0)
        {
            isFacingLeft = false;
        }

        // Movimento horizontal.
        Velocity = new Vector2(
            direction * Speed,
            Velocity.Y
        );

        // Movimenta o personagem considerando as colisões.
        MoveAndSlide();

        // Atualiza a animação.
        AtualizarAnimacao(direction);

        // Controle do som dos passos.
        if (IsOnFloor() && Mathf.Abs(direction) > 0.01f)
        {
            if (!somPassos.Playing)
            {
                somPassos.Play();
            }
        }
        else
        {
            if (somPassos.Playing)
            {
                somPassos.Stop();
            }
        }

        // Lançamento da faca.
        if (Input.IsActionJustPressed("throw_knife"))
        {
            ThrowKnife();
        }

        // Final da descida pelo cano.
        if (isDescendingPipe && IsOnFloor())
        {
            isDescendingPipe = false;

            GD.Print("Jogador terminou a descida!");
        }
    }


	private void AtualizarAnimacao(float direction)
	{
		if (!IsOnFloor())
		{
			playerAnimation.Play("jump");
		}
		else if (direction != 0)
		{
			playerAnimation.Play("walk");
		}
		else
		{
			playerAnimation.Play("default");
		}

		// Inverte o personagem conforme a direção
		if (direction < 0)
		{
			playerAnimation.FlipH = true;
		}
		else if (direction > 0)
		{
			playerAnimation.FlipH = false;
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

        float direction = isFacingLeft ? -1 : 1;

        knife.SetDirection(direction);

        GD.Print("Faca lançada!");
    }
}
