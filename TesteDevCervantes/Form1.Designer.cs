namespace TesteDevCervantes;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        txtId = new TextBox();
        txtTexto = new TextBox();
        lblId = new Label();
        lblTexto = new Label();
        btnCriar = new Button();
        btnEditar = new Button();
        btnExcluir = new Button();
        dataGridView1 = new DataGridView();
        groupBox1 = new GroupBox();
        groupBox2 = new GroupBox();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        SuspendLayout();
        // 
        // txtId
        // 
        txtId.Font = new Font("Segoe UI", 10F);
        txtId.Location = new Point(20, 45);
        txtId.Name = "txtId";
        txtId.Size = new Size(150, 25);
        txtId.TabIndex = 0;
        // 
        // txtTexto
        // 
        txtTexto.Font = new Font("Segoe UI", 10F);
        txtTexto.Location = new Point(20, 105);
        txtTexto.Name = "txtTexto";
        txtTexto.Size = new Size(300, 25);
        txtTexto.TabIndex = 1;
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblId.Location = new Point(20, 22);
        lblId.Name = "lblId";
        lblId.Size = new Size(68, 19);
        lblId.TabIndex = 2;
        lblId.Text = "Numero:";
        lblId.Click += lblId_Click;
        // 
        // lblTexto
        // 
        lblTexto.AutoSize = true;
        lblTexto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTexto.Location = new Point(20, 82);
        lblTexto.Name = "lblTexto";
        lblTexto.Size = new Size(50, 19);
        lblTexto.TabIndex = 3;
        lblTexto.Text = "Texto:";
        // 
        // btnCriar
        // 
        btnCriar.BackColor = Color.FromArgb(46, 204, 113);
        btnCriar.FlatStyle = FlatStyle.Flat;
        btnCriar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCriar.ForeColor = Color.White;
        btnCriar.Location = new Point(20, 150);
        btnCriar.Name = "btnCriar";
        btnCriar.Size = new Size(95, 40);
        btnCriar.TabIndex = 2;
        btnCriar.Text = "Criar";
        btnCriar.UseVisualStyleBackColor = false;
        btnCriar.Click += btnCriar_Click;
        // 
        // btnEditar
        // 
        btnEditar.BackColor = Color.FromArgb(52, 152, 219);
        btnEditar.FlatStyle = FlatStyle.Flat;
        btnEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEditar.ForeColor = Color.White;
        btnEditar.Location = new Point(125, 150);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(95, 40);
        btnEditar.TabIndex = 3;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = false;
        btnEditar.Click += btnEditar_Click;
        // 
        // btnExcluir
        // 
        btnExcluir.BackColor = Color.FromArgb(231, 76, 60);
        btnExcluir.FlatStyle = FlatStyle.Flat;
        btnExcluir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnExcluir.ForeColor = Color.White;
        btnExcluir.Location = new Point(230, 150);
        btnExcluir.Name = "btnExcluir";
        btnExcluir.Size = new Size(95, 40);
        btnExcluir.TabIndex = 4;
        btnExcluir.Text = "Excluir";
        btnExcluir.UseVisualStyleBackColor = false;
        btnExcluir.Click += btnExcluir_Click;
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.BackgroundColor = Color.White;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new Point(20, 30);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new Size(500, 300);
        dataGridView1.TabIndex = 5;
        dataGridView1.CellClick += dataGridView1_CellClick;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(txtId);
        groupBox1.Controls.Add(lblId);
        groupBox1.Controls.Add(btnExcluir);
        groupBox1.Controls.Add(lblTexto);
        groupBox1.Controls.Add(btnEditar);
        groupBox1.Controls.Add(txtTexto);
        groupBox1.Controls.Add(btnCriar);
        groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        groupBox1.Location = new Point(20, 20);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(350, 210);
        groupBox1.TabIndex = 6;
        groupBox1.TabStop = false;
        groupBox1.Text = "Cadastro";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(dataGridView1);
        groupBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        groupBox2.Location = new Point(20, 250);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(540, 350);
        groupBox2.TabIndex = 7;
        groupBox2.TabStop = false;
        groupBox2.Text = "Lista de Cadastros";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 240, 241);
        ClientSize = new Size(584, 621);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sistema de Cadastro - PostgreSQL";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        groupBox2.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.TextBox txtTexto;
    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.Label lblTexto;
    private System.Windows.Forms.Button btnCriar;
    private System.Windows.Forms.Button btnEditar;
    private System.Windows.Forms.Button btnExcluir;
    private System.Windows.Forms.DataGridView dataGridView1;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.GroupBox groupBox2;
}