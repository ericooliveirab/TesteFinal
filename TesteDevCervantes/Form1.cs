using System;
using System.Windows.Forms;

namespace TesteDevCervantes;

public partial class Form1 : Form
{
    private readonly CadastroRepository _repository = new();
    private int? _idSelecionado = null; // Guarda o ID selecionado para editar/excluir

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
            if (string.IsNullOrWhiteSpace(txtTexto.Text))
            {
                MessageBox.Show("O campo Texto é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTexto.Focus();
                return;
            }

            // Valida o campo Numero
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            if (!int.TryParse(txtId.Text, out int numero))
            {
                MessageBox.Show("O campo Número deve ser um número válido!", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtId.Focus();
                return;
            }

            // Cria objeto (ID não é passado, o banco gera)
            var cadastro = new CadastroCoisa
            {
                Texto = txtTexto.Text,
                Numero = numero
            };

            // Salva no banco
            var novoId = await _repository.Criar(cadastro);

            MessageBox.Show($"Cadastro criado com sucesso!\nID gerado: {novoId}", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimparCampos();
            await CarregarDados();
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
            // Verifica se há um cadastro selecionado
            if (_idSelecionado == null)
            {
                MessageBox.Show("Selecione um cadastro na lista para editar!", "Atenção",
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

            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            if (!int.TryParse(txtId.Text, out int numero))
            {
                MessageBox.Show("O campo Número deve ser um número válido!", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtId.Focus();
                return;
            }

            var cadastro = new CadastroCoisa
            {
                Id = _idSelecionado.Value, // Usa o ID selecionado (não muda)
                Texto = txtTexto.Text,
                Numero = numero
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
            if (_idSelecionado == null)
            {
                MessageBox.Show("Selecione um cadastro para excluir!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir o cadastro ID {_idSelecionado}?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                await _repository.Deletar(_idSelecionado.Value);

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
                // Oculta a coluna ID
                dataGridView1.Columns["Id"]!.Visible = false;

                dataGridView1.Columns["Numero"]!.HeaderText = "Número";
                dataGridView1.Columns["Numero"]!.Width = 100;

                dataGridView1.Columns["Texto"]!.HeaderText = "Texto";
                dataGridView1.Columns["Texto"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
        _idSelecionado = null; // Limpa a seleção
    }

    private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Guarda o ID do registro selecionado (não mostra no campo)
            var idValue = row.Cells["Id"].Value?.ToString();
            if (!string.IsNullOrEmpty(idValue))
            {
                _idSelecionado = int.Parse(idValue);
            }

            // Preenche o campo Numero (editável)
            txtId.Text = row.Cells["Numero"].Value?.ToString();

            // Preenche o campo Texto (editável)
            txtTexto.Text = row.Cells["Texto"].Value?.ToString();
        }
    }

    private void lblId_Click(object sender, EventArgs e)
    {
        // Método vazio
    }
}