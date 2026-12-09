
using Godot;

public partial class MenuPausa : Control
{
    private Button botaoContinuar;
    private Button botaoReiniciar;
    private Button botaoSair;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        botaoContinuar = GetNode<Button>(
            "FundoPausa/OrganizacaoPausa/Organizacao/BotoesPausa/BotaoContinuar"
        );

        botaoReiniciar = GetNode<Button>(
            "FundoPausa/OrganizacaoPausa/Organizacao/BotoesPausa/BotaoReiniciar"
        );

        botaoSair = GetNode<Button>(
            "FundoPausa/OrganizacaoPausa/Organizacao/BotoesPausa/BotaoSair"
        );

        botaoContinuar.Pressed += ContinuarJogo;
        botaoReiniciar.Pressed += ReiniciarJogo;
        botaoSair.Pressed += SairDoJogo;

        Visible = false;
    }

    private void ContinuarJogo()
    {
        Visible = false;
        GetTree().Paused = false;
    }

    private void ReiniciarJogo()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }

    private void SairDoJogo()
    {
        GetTree().Paused = false;
        GetTree().Quit();
    }

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("pause"))
		{
			Visible = !Visible;
			GetTree().Paused = Visible;

			GetViewport().SetInputAsHandled();
		}
	}
}
