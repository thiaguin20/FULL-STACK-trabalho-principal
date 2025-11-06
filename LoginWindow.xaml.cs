using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using OFICINA.Data;
using OFICINA.Classes;


namespace OFICINA
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Entrar_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Password.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Gera o hash da senha digitada
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.Default.GetBytes(senha);
                var hash = sha.ComputeHash(bytes);
                var senhaHash = Convert.ToBase64String(hash);

                using (var db = DbContextHelper.Create())
                {
                    var usuario = db.Usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senhaHash);

                    if (usuario != null)
                    {
                        // Abre a tela principal e fecha o login
                        TelaPrincipal tela = new TelaPrincipal(usuario);
                        tela.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Email ou senha incorretos.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void Cadastrar_Click(object sender, RoutedEventArgs e)
        {
            Cadastro telaCadastro = new Cadastro();
            telaCadastro.ShowDialog();
        }

       
        }
    }
