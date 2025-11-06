using System.Linq;
using System.Windows;
using OFICINA.Data;

namespace OFICINA
{
    public partial class Precos : Window
    {
        public Precos()
        {
            InitializeComponent();
            CarregarPrecos();
        }

        private void CarregarPrecos()
        {
            using (var db = DbContextHelper.Create())
            {
                lvPrecos.ItemsSource = db.Servicos.ToList(); // ajuste conforme sua classe
            }
        }

        private void Adicionar_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Função de adicionar preço será implementada futuramente.",
                "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
        }


    }
}
