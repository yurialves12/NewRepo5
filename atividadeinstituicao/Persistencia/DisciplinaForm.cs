using Modelo;
using Servico;
using System;
using System.Drawing; // Necessário para desenhar via código
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SegundoProjeto // Ajustado para o nome do seu projeto
{
    public class DisciplinaForm : Form
    {
        // 1. Declaramos os componentes que estavam dando erro de "não existe"
        private TextBox txtNome;
        private TextBox txtCargaHoraria;
        private Button buttonGravar;
        private DataGridView dgvDisciplinas;
        private Label lblNome;
        private Label lblCargaHoraria;

        private DisciplinaServico disciplinaServico;

        // String de conexão direta para evitar erro de configuração
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=IES_DB;Integrated Security=True";

        public DisciplinaForm()
        {
            // 2. Trocamos o InitializeComponent por uma função nossa que cria a tela
            CriarTelaViaCodigo();

            disciplinaServico = new DisciplinaServico(new SqlConnection(connectionString));
            AtualizarDataGridView();
        }

        // Função que "desenha" os botões na tela usando código
        private void CriarTelaViaCodigo()
        {
            this.Size = new Size(400, 450);
            this.Text = "Cadastro de Disciplinas";

            lblNome = new Label() { Text = "Nome:", Location = new Point(20, 20) };
            txtNome = new TextBox() { Location = new Point(20, 40), Width = 200 };

            lblCargaHoraria = new Label() { Text = "Carga Horária:", Location = new Point(20, 70) };
            txtCargaHoraria = new TextBox() { Location = new Point(20, 90), Width = 100 };

            buttonGravar = new Button() { Text = "Gravar", Location = new Point(20, 130) };
            buttonGravar.Click += buttonGravar_Click; // Liga o clique do botão à função

            dgvDisciplinas = new DataGridView() { Location = new Point(20, 170), Size = new Size(340, 200) };

            // Adiciona tudo na janela
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
            this.Controls.Add(lblCargaHoraria);
            this.Controls.Add(txtCargaHoraria);
            this.Controls.Add(buttonGravar);
            this.Controls.Add(dgvDisciplinas);
        }

        private void buttonGravar_Click(object sender, EventArgs e)
        {
            try
            {
                var novaDisciplina = new Disciplina()
                {
                    Nome = txtNome.Text,
                    CargaHoraria = Convert.ToInt32(txtCargaHoraria.Text)
                };

                disciplinaServico.Gravar(novaDisciplina);
                AtualizarDataGridView();
                MessageBox.Show("Gravação realizada com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro: " + ex.Message);
            }
        }

        private void AtualizarDataGridView()
        {
            try
            {
                dgvDisciplinas.DataSource = null;
                dgvDisciplinas.DataSource = disciplinaServico.ObterTodas();
            }
            catch
            {
              
            }
        }
    }
}