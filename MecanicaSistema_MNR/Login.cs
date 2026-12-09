namespace MecanicaSistema_MNR
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnLogar_Click(object sender, EventArgs e)
        {
            //Verificação se os campos combinam para autenticação
            if (txtLogin.Text == "jailson" && txtSenha.Text == "mendes")
            {
               //Instanciar a outra tela a ser aberta
                telaInicial menu = new telaInicial();
                
                //Ocultar a tela de login
                this.Hide();

                //Abrir a tela inicial, o Menu
                menu.ShowDialog();
            }
        }
    }

}
