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
        this.txtId = new System.Windows.Forms.TextBox();
        this.txtTexto = new System.Windows.Forms.TextBox();
        this.lblId = new System.Windows.Forms.Label();
        this.lblTexto = new System.Windows.Forms.Label();
        this.btnCriar = new System.Windows.Forms.Button();
        this.btnEditar = new System.Windows.Forms.Button();
        this.btnExcluir = new System.Windows.Forms.Button();
        this.dataGridView1 = new System.Windows.Forms.DataGridView();
        this.groupBox1 = new System.Windows.Forms.GroupBox();
        this.groupBox2 = new System.Windows.Forms.GroupBox();
        ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
        this.groupBox1.SuspendLayout();
        this.groupBox2.SuspendLayout();
        this.SuspendLayout();
        // 
        // txtId
        // 
        this.txtId.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtId.Location = new System.Drawing.Point(20, 45);
        this.txtId.Name = "txtId";
        this.txtId.Size = new System.Drawing.Size(150, 25);
        this.txtId.TabIndex = 0;
        // 
        // txtTexto
        // 
        this.txtTexto.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtTexto.Location = new System.Drawing.Point(20, 105);
        this.txtTexto.Name = "txtTexto";
        this.txtTexto.Size = new System.Drawing.Size(300, 25);
        this.txtTexto.TabIndex = 1;
        // 
        // lblId
        // 
        this.lblId.AutoSize = true;
        this.lblId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblId.Location = new System.Drawing.Point(20, 22);
        this.lblId.Name = "lblId";
        this.lblId.Size = new System.Drawing.Size(100, 19);
        this.lblId.TabIndex = 2;
        this.lblId.Text = "ID (Numerico):";
        // 
        // lblTexto
        // 
        this.lblTexto.AutoSize = true;
        this.lblTexto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblTexto.Location = new System.Drawing.Point(20, 82);
        this.lblTexto.Name = "lblTexto";
        this.lblTexto.Size = new System.Drawing.Size(50, 19);
        this.lblTexto.TabIndex = 3;
        this.lblTexto.Text = "Texto:";
        // 
        // btnCriar
        // 
        this.btnCriar.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
        this.btnCriar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCriar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnCriar.ForeColor = System.Drawing.Color.White;
        this.btnCriar.Location = new System.Drawing.Point(20, 150);
        this.btnCriar.Name = "btnCriar";
        this.btnCriar.Size = new System.Drawing.Size(95, 40);
        this.btnCriar.TabIndex = 2;
        this.btnCriar.Text = "Criar";
        this.btnCriar.UseVisualStyleBackColor = false;
        this.btnCriar.Click += new System.EventHandler(this.btnCriar_Click);
        // 
        // btnEditar
        // 
        this.btnEditar.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEditar.ForeColor = System.Drawing.Color.White;
        this.btnEditar.Location = new System.Drawing.Point(125, 150);
        this.btnEditar.Name = "btnEditar";
        this.btnEditar.Size = new System.Drawing.Size(95, 40);
        this.btnEditar.TabIndex = 3;
        this.btnEditar.Text = "Editar";
        this.btnEditar.UseVisualStyleBackColor = false;
        this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
        // 
        // btnExcluir
        // 
        this.btnExcluir.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExcluir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnExcluir.ForeColor = System.Drawing.Color.White;
        this.btnExcluir.Location = new System.Drawing.Point(230, 150);
        this.btnExcluir.Name = "btnExcluir";
        this.btnExcluir.Size = new System.Drawing.Size(95, 40);
        this.btnExcluir.TabIndex = 4;
        this.btnExcluir.Text = "Excluir";
        this.btnExcluir.UseVisualStyleBackColor = false;
        this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
        // 
        // dataGridView1
        // 
        this.dataGridView1.AllowUserToAddRows = false;
        this.dataGridView1.AllowUserToDeleteRows = false;
        this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
        this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dataGridView1.Location = new System.Drawing.Point(20, 30);
        this.dataGridView1.Name = "dataGridView1";
        this.dataGridView1.ReadOnly = true;
        this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dataGridView1.Size = new System.Drawing.Size(500, 300);
        this.dataGridView1.TabIndex = 5;
        this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
        // 
        // groupBox1
        // 
        this.groupBox1.Controls.Add(this.txtId);
        this.groupBox1.Controls.Add(this.lblId);
        this.groupBox1.Controls.Add(this.btnExcluir);
        this.groupBox1.Controls.Add(this.lblTexto);
        this.groupBox1.Controls.Add(this.btnEditar);
        this.groupBox1.Controls.Add(this.txtTexto);
        this.groupBox1.Controls.Add(this.btnCriar);
        this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.groupBox1.Location = new System.Drawing.Point(20, 20);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new System.Drawing.Size(350, 210);
        this.groupBox1.TabIndex = 6;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "Cadastro";
        // 
        // groupBox2
        // 
        this.groupBox2.Controls.Add(this.dataGridView1);
        this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.groupBox2.Location = new System.Drawing.Point(20, 250);
        this.groupBox2.Name = "groupBox2";
        this.groupBox2.Size = new System.Drawing.Size(540, 350);
        this.groupBox2.TabIndex = 7;
        this.groupBox2.TabStop = false;
        this.groupBox2.Text = "Lista de Cadastros";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
        this.ClientSize = new System.Drawing.Size(584, 621);
        this.Controls.Add(this.groupBox2);
        this.Controls.Add(this.groupBox1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Sistema de Cadastro - PostgreSQL";
        ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
        this.groupBox1.ResumeLayout(false);
        this.groupBox1.PerformLayout();
        this.groupBox2.ResumeLayout(false);
        this.ResumeLayout(false);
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