namespace PapelariaApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTestar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = PapelariaApp.Database.Conexao.Criar())
                {
                    conn.Open();
                    MessageBox.Show("Conectado ao MySQL!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}
