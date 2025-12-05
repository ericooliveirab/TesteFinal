using System;
using System.Windows.Forms;

namespace TesteDevCervantes;

public partial class Form1 : Form
{
    private readonly CadastroRepository _repository = new();

    public Form1()
    {
        InitializeComponent();
        Load += async (s, e) => await CarregarDados();
    }

    private async void btnCriar_Click(object sender, EventArgs e)
    {
        try
        {
            // Validação básica
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("O campo ID é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTexto.Text))
            {
                MessageBox.Show("O campo Texto é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTexto.Focus();
                return;
            }

            // Cria objeto
            var cadastro = new CadastroCoisa
            {
                Id = int.Parse(txtId.Text),
                Texto = txtTexto.Text
            };

            // Salva no banco
            await _repository.Criar(cadastro);

            MessageBox.Show("Cadastro criado com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimparCampos();
            await CarregarDados();
        }
        catch (FormatException)
        {
            MessageBox.Show("O ID deve ser um número válido!", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtId.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao criar cadastro:\n{ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnEditar_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um cadastro para editar!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTexto.Text))
            {
                MessageBox.Show("O campo Texto é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTexto.Focus();
                return;
            }

            var cadastro = new CadastroCoisa
            {
                Id = int.Parse(txtId.Text),
                Texto = txtTexto.Text
            };

            await _repository.Atualizar(cadastro);

            MessageBox.Show("Cadastro atualizado com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimparCampos();
            await CarregarDados();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao atualizar cadastro:\n{ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnExcluir_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um cadastro para excluir!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir o cadastro {id}?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                await _repository.Deletar(id);

                MessageBox.Show("Cadastro excluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                await CarregarDados();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao excluir cadastro:\n{ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CarregarDados()
    {
        try
        {
            var cadastros = await _repository.ListarTodos();
            dataGridView1.DataSource = cadastros;

            // Configura largura das colunas
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].Width = 80;
                dataGridView1.Columns["Texto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar dados:\n{ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LimparCampos()
    {
        txtId.Clear();
        txtTexto.Clear();
        txtId.Focus();
    }

    private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtId.Text = row.Cells["Id"].Value?.ToString();
            txtTexto.Text = row.Cells["Texto"].Value?.ToString();
        }
    }
}