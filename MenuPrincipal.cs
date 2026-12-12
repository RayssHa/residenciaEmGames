using Godot;

public partial class MenuPrincipal : Control
{
	public static bool JaIniciado { get; set; } = false;
	public static bool EstaVisivel { get; private set; } = false;

	private TextureButton botaoIniciar;
	private TextureButton botaoOpcoes;
	private TextureButton botaoSair;

	public override void _Ready()
	{
		// Permite que o menu funcione mesmo com o jogo pausado.
		ProcessMode = ProcessModeEnum.Always;

		botaoIniciar = GetNode<TextureButton>("Botoes/BotaoIniciar");
		botaoOpcoes = GetNode<TextureButton>("Botoes/BotaoOpcoes");
		botaoSair = GetNode<TextureButton>("Botoes/BotaoSair");

		botaoIniciar.Pressed += IniciarJogo;
		botaoOpcoes.Pressed += AbrirOpcoes;
		botaoSair.Pressed += SairDoJogo;

		if (JaIniciado)
		{
			Visible = false;
			EstaVisivel = false;
		}
		else
		{
			Visible = true;
			EstaVisivel = true;
			GetTree().Paused = true;
		}
	}

	public override void _ExitTree()
	{
		EstaVisivel = false;
	}

	private void IniciarJogo()
	{
		JaIniciado = true;
		EstaVisivel = false;
		Visible = false;
		GetTree().Paused = false;

		GD.Print("Jogo iniciado!");
	}

	private void AbrirOpcoes()
	{
		GD.Print("Botão de opções pressionado!");
	}

	private void SairDoJogo()
	{
		GetTree().Quit();
	}
}
