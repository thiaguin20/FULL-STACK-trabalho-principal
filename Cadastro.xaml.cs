using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using OFICINA.Data;
using OFICINA.Classes;

namespace OFICINA
{
    public partial class Cadastro : Window
    {
        public Cadastro()
        {
            InitializeComponent();
        }

        private void Salvar_Click(object sender, RoutedEventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            string senha = txtSenha.Password.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha os campos obrigatórios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = DbContextHelper.Create())
            {
                // Verifica se já existe email
                if (db.Usuarios.Any(u => u.Email == email))
                {
                    MessageBox.Show("Já existe um usuário com esse email.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Hash da senha
                using (var sha = SHA256.Create())
                {
                    var bytes = Encoding.Default.GetBytes(senha);
                    var hash = sha.ComputeHash(bytes);
                    var senhaHash = Convert.ToBase64String(hash);

                    var novo = new Usuario
                    {
                        Nome = nome,
                        Email = email,
                        Telefone = telefone,
                        Senha = senhaHash
                    };

                    db.Usuarios.Add(novo);
                    db.SaveChanges();

                    MessageBox.Show("Cadastro realizado com sucesso!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
        }
    }
}
