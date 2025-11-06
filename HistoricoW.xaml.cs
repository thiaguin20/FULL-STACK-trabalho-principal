using System.Linq;
using System.Windows;
using OFICINA.Classes;
using OFICINA.Data;

namespace OFICINA
{
    public partial class HistoricoW : Window
    {
        public HistoricoW(int? usuarioId = null)
        {
            InitializeComponent();

            if (usuarioId.HasValue)
                CarregarHistorico(usuarioId.Value); // histórico do usuário
            else
                CarregarHistorico(); // histórico completo
        }

        // Histórico completo
        private void CarregarHistorico()
        {
            using (var db = DbContextHelper.Create())
            {
                dgHistorico.ItemsSource = db.Historicos
                                            .OrderByDescending(h => h.Data)
                                            .ToList();
            }
        }

        // Histórico filtrado pelo usuário
        private void CarregarHistorico(int usuarioId)
        {
            using (var db = DbContextHelper.Create())
            {
                dgHistorico.ItemsSource = db.Historicos
                                            .Where(h => h.UsuarioId == usuarioId)
                                            .OrderByDescending(h => h.Data)
                                            .ToList();
            }
        }
    }
}
