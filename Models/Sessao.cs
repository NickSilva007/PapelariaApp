namespace PapelariaApp.Models;

/// <summary>Guarda o usuário que fez login enquanto o sistema está aberto.</summary>
public static class Sessao
{
    public static Usuario? UsuarioLogado { get; set; }

    public static bool Pode(params string[] perfis)
    {
        string? perfil = UsuarioLogado?.Perfil;
        return perfil == "ADMIN" || (perfil != null && perfis.Contains(perfil));
    }
}
