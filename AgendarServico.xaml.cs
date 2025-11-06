using System;
using System.Linq;
using System.Windows;
using OFICINA.Data;
using OFICINA.Classes;

namespace OFICINA
{
    public partial class AgendarServico : Window
    {
        private readonly Usuario usuarioLogado; // guarda o usuário atual

        public AgendarServico(Usuario usuario)
        {
            InitializeComponent();
            usuarioLogado = usuario;
        }

        private void Salvar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtServico.Text) || dpData.SelectedDate == null)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios!", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime dataSelecionada = dpData.SelectedDate.Value;
            string observacoes = txtObservacoes.Text.Trim();

            using (var db = DbContextHelper.Create())
            {
                // Exemplo: procura o serviço pelo nome digitado (supondo que existe tabela Servicos)
                var servico = db.Servicos.FirstOrDefault(s => s.Nome == txtServico.Text);
                if (servico == null)
                {
                    MessageBox.Show("Serviço não encontrado no banco de dados!", "Erro",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verifica se o usuário já tem agendamento nesse dia
                bool existe = db.Agendamentos.Any(a => a.UsuarioId == usuarioLogado.Id && a.Data == dataSelecionada);
                if (existe)
                {
                    MessageBox.Show("Você já possui um agendamento nesta data!", "Aviso",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var novoAgendamento = new Agendamento
                {
                    UsuarioId = usuarioLogado.Id,
                    ServicoId = servico.Id,
                    Data = dataSelecionada,
                    Observacoes = observacoes,
                    Status = "Pendente"
                };

                db.Agendamentos.Add(novoAgendamento);
                db.SaveChanges();
            }

            MessageBox.Show("Agendamento salvo com sucesso!", "Sucesso",
                MessageBoxButton.OK, MessageBoxImage.Information);

            var telaPrincipal = new TelaPrincipal(usuarioLogado);
            telaPrincipal.Show();
            this.Close();
        }
    }
}
