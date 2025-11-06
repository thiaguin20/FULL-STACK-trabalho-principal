using System.Linq;
using System.Windows;
using OFICINA.Data;
using OFICINA.Classes;

namespace OFICINA
{
    public partial class Agendado : Window
    {
        private readonly Usuario usuarioLogado;

        public Agendado(Usuario usuario)
        {
            InitializeComponent();
            usuarioLogado = usuario;
            CarregarAgendamentos();
        }

        private void CarregarAgendamentos()
        {
            using (var db = DbContextHelper.Create())
            {
                // Junta com as tabelas relacionadas (Usuário e Serviço)
                var lista = (from a in db.Agendamentos
                             join u in db.Usuarios on a.UsuarioId equals u.Id
                             join s in db.Servicos on a.ServicoId equals s.Id
                             where a.UsuarioId == usuarioLogado.Id
                             select new
                             {
                                 Cliente = u.Nome,
                                 Servico = s.Nome,
                                 Data = a.Data,
                                 Observacoes = a.Observacoes,
                                 Status = a.Status
                             }).ToList();

                dgAgendamentos.ItemsSource = lista;
            }
        }
    }
}
