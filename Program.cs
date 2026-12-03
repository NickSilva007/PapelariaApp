using PapelariaApp.Forms;

namespace PapelariaApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Primeiro o login; só abre o menu principal se for aprovado
        using (var login = new FrmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK) return;
        }

        Application.Run(new FrmPrincipal());
    }
}
