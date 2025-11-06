using System.Windows;
using OFICINA.Classes; // Onde está sua classe Usuario

namespace OFICINA
{
    public partial class TelaPrincipal : Window
    {
        private Usuario usuarioLogado;

        public TelaPrincipal(Usuario usuario)
        {
            InitializeComponent();
            usuarioLogado = usuario;

            // Exemplo: mostrar o nome do usuário em um Label
            lblUsuario.Content = "Bem-vindo, " + usuarioLogado.Nome ;
        }

        private void BtnAgendar_Click(object sender, RoutedEventArgs e)
        {
            AgendarServico agendar = new AgendarServico(usuarioLogado);
            agendar.ShowDialog();
        }

        private void BtnHistorico_Click(object sender, RoutedEventArgs e)
        {
            HistoricoW historicoW = new HistoricoW();
            historicoW.ShowDialog();
        }

        private void BtnPrecos_Click(object sender, RoutedEventArgs e)
        {
            Precos precos = new Precos();
            precos.ShowDialog();
        }

        private void BtnListar_Click(object sender, RoutedEventArgs e)
        {
            Agendado agendado = new Agendado(usuarioLogado);
            agendado.ShowDialog();

        }

        private void BtnLogoff_Click(object sender, RoutedEventArgs e)
        {
            // Cria uma nova instância da tela de login
            LoginWindow login = new LoginWindow();

            // Mostra a tela de login
            login.Show();

            // Fecha a tela atual (principal)
            this.Close();
        }

    }
}
