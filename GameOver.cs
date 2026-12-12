using Godot;

public partial class GameOver : Control
{
	public static bool EstaVisivel { get; private set; } = false;
	public static GameOver InstanciaAtual { get; private set; }

	private TextureButton botaoTentarNovamente;
	private TextureButton botaoMenuPrincipal;

	public static void Mostrar()
	{
		InstanciaAtual?.AbrirGameOver();
	}

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		InstanciaAtual = this;
		Visible = false;
		EstaVisivel = false;

		botaoTentarNovamente = GetNode<TextureButton>("Organizacao/BotoesGameOver/BotaoTentarNovamente");
		botaoMenuPrincipal = GetNode<TextureButton>("Organizacao/BotoesGameOver/BotaoMenuPrincipal");

		botaoTentarNovamente.Pressed += TentarNovamente;
		botaoMenuPrincipal.Pressed += VoltarAoMenuPrincipal;
	}

	public override void _ExitTree()
	{
		if (InstanciaAtual == this)
		{
			InstanciaAtual = null;
		}
		EstaVisivel = false;
	}

	private void AbrirGameOver()
	{
		if (Visible)
		{
			return;
		}

		Visible = true;
		EstaVisivel = true;
		GetTree().Paused = true;
	}

	private void TentarNovamente()
	{
		Visible = false;
		EstaVisivel = false;
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	private void VoltarAoMenuPrincipal()
	{
		Visible = false;
		EstaVisivel = false;
		MenuPrincipal.JaIniciado = false;
		Door.NextSpawnPoint = null;
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://main.tscn");
	}
}
