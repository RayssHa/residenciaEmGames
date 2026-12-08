using Godot;
using System;

public partial class MenuPrincipal : Control
{
private Button botaoIniciar;
    private Button botaoOpcoes;
    private Button botaoSair;

    public override void _Ready()
    {
        // Mantém o menu funcionando mesmo com o jogo pausado.
        ProcessMode = ProcessModeEnum.Always;

        // Localiza os botões na árvore de cenas.
        botaoIniciar = GetNode<Button>("Botoes/BotaoIniciar");
        botaoOpcoes = GetNode<Button>("Botoes/BotaoOpcoes");
        botaoSair = GetNode<Button>("Botoes/BotaoSair");

        // Conecta os eventos dos botões.
        botaoIniciar.Pressed += IniciarJogo;
        botaoOpcoes.Pressed += AbrirOpcoes;
        botaoSair.Pressed += SairDoJogo;

        // Começa com o jogo pausado.
        GetTree().Paused = true;
    }

    private void IniciarJogo()
    {
        GetTree().Paused = false;
        Visible = false;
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
