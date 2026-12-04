using PapelariaApp.Forms;

namespace PapelariaApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => MostrarErro(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            if (e.ExceptionObject is Exception ex) MostrarErro(ex);
        };

        // Primeiro o login; só abre o menu principal se for aprovado
        using (var login = new FrmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK) return;
        }

        Application.Run(new FrmPrincipal());
    }

    private static void MostrarErro(Exception ex)
    {
        MessageBox.Show("Ocorreu um erro inesperado:\n" + ex.Message, "Erro",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
