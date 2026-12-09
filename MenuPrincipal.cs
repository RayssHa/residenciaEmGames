
using Godot;

public partial class MenuPrincipal : Control
{
    private Button botaoIniciar;
    private Button botaoOpcoes;
    private Button botaoSair;

    public override void _Ready()
    {
        // Permite que o menu funcione mesmo com o jogo pausado.
        ProcessMode = ProcessModeEnum.Always;

        // Localiza os botões na estrutura atual.
        botaoIniciar = GetNode<Button>(
            "PainelCentral/Organizacao/Botoes/BotaoIniciar"
        );

        botaoOpcoes = GetNode<Button>(
            "PainelCentral/Organizacao/Botoes/BotaoOpcoes"
        );

        botaoSair = GetNode<Button>(
            "PainelCentral/Organizacao/Botoes/BotaoSair"
        );

        // Conecta os sinais.
        botaoIniciar.Pressed += IniciarJogo;
        botaoOpcoes.Pressed += AbrirOpcoes;
        botaoSair.Pressed += SairDoJogo;

        // Inicia com o jogo pausado.
        GetTree().Paused = true;
    }

    private void IniciarJogo()
    {
        GetTree().Paused = false;
        Visible = false;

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
