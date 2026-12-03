namespace PapelariaApp.Models;

/// <summary>Guarda o usuário que fez login enquanto o sistema está aberto.</summary>
public static class Sessao
{
    public static Usuario? UsuarioLogado { get; set; }
}
