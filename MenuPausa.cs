using Godot;

public partial class MenuPausa : Control
{
	private TextureButton botaoContinuar;
	private TextureButton botaoReiniciar;
	private TextureButton botaoOpcoes;
	private TextureButton botaoMenuPrincipal;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		botaoContinuar = GetNode<TextureButton>("Organizacao/BotoesPausa/BotaoContinuar");
		botaoReiniciar = GetNode<TextureButton>("Organizacao/BotoesPausa/BotaoReiniciar");
		botaoOpcoes = GetNode<TextureButton>("Organizacao/BotoesPausa/BotaoOpcoes");
		botaoMenuPrincipal = GetNode<TextureButton>("Organizacao/BotoesPausa/BotaoMenuPrincipal");

		botaoContinuar.Pressed += ContinuarJogo;
		botaoReiniciar.Pressed += ReiniciarJogo;
		botaoOpcoes.Pressed += AbrirOpcoes;
		botaoMenuPrincipal.Pressed += VoltarAoMenuPrincipal;

		Visible = false;
	}

	private void ContinuarJogo()
	{
		Visible = false;
		GetTree().Paused = false;
	}

	private void ReiniciarJogo()
	{
		Visible = false;
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	private void AbrirOpcoes()
	{
		GD.Print("Botão de opções pressionado!");
	}

	private void VoltarAoMenuPrincipal()
	{
		Visible = false;
		MenuPrincipal.JaIniciado = false;
		Door.NextSpawnPoint = null;
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://main.tscn");
	}

	public override void _Input(InputEvent @event)
	{
		if (MenuPrincipal.EstaVisivel || GameOver.EstaVisivel)
		{
			return;
		}

		if (@event.IsActionPressed("pause"))
		{
			Visible = !Visible;
			GetTree().Paused = Visible;

			GetViewport().SetInputAsHandled();
		}
	}
}
