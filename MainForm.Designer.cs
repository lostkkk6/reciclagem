namespace ReciclagemWinForms
{
    partial class MainForm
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnFechar = new System.Windows.Forms.Button();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnAtribuirCliente = new System.Windows.Forms.Button();
            this.btnPagamentoCliente = new System.Windows.Forms.Button();
            this.btnAdicionarPedido = new System.Windows.Forms.Button();
            this.btnDeletarPedido = new System.Windows.Forms.Button();
            this.btnImportarXml = new System.Windows.Forms.Button();
            this.chkColeta = new System.Windows.Forms.CheckBox();
            this.gridItens = new System.Windows.Forms.DataGridView();
            this.colMaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.txtPesoKg = new System.Windows.Forms.TextBox();
            this.txtValorKg = new System.Windows.Forms.TextBox();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.lblPesoKg = new System.Windows.Forms.Label();
            this.lblValorKg = new System.Windows.Forms.Label();
            this.lblMaterial = new System.Windows.Forms.Label();
            this.pnlTotais = new System.Windows.Forms.Panel();
            this.lblTotalPeso = new System.Windows.Forms.Label();
            this.lblTotalPagar = new System.Windows.Forms.Label();
            this.gridDetalhesPedido = new System.Windows.Forms.DataGridView();
            this.colDetMaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetValorKg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetPeso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.colPedidoNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedidoValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedidoCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.pnlAcoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItens)).BeginInit();
            this.pnlTotais.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalhesPedido)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btnFechar);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1273, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(1239, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Compras";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnFechar
            // 
            this.btnFechar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFechar.Location = new System.Drawing.Point(1239, 0);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(34, 30);
            this.btnFechar.TabIndex = 1;
            this.btnFechar.Text = "X";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 30);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.pnlAcoes);
            this.splitMain.Panel1.Controls.Add(this.gridItens);
            this.splitMain.Panel1.Controls.Add(this.btnFinalizar);
            this.splitMain.Panel1.Controls.Add(this.btnAdicionar);
            this.splitMain.Panel1.Controls.Add(this.txtPesoKg);
            this.splitMain.Panel1.Controls.Add(this.txtValorKg);
            this.splitMain.Panel1.Controls.Add(this.txtMaterial);
            this.splitMain.Panel1.Controls.Add(this.lblPesoKg);
            this.splitMain.Panel1.Controls.Add(this.lblValorKg);
            this.splitMain.Panel1.Controls.Add(this.lblMaterial);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.pnlTotais);
            this.splitMain.Panel2.Controls.Add(this.gridDetalhesPedido);
            this.splitMain.Panel2.Controls.Add(this.gridPedidos);
            this.splitMain.Size = new System.Drawing.Size(1273, 650);
            this.splitMain.SplitterDistance = 526;
            this.splitMain.TabIndex = 1;
            // 
            // pnlAcoes
            // 
            this.pnlAcoes.Controls.Add(this.btnAtribuirCliente);
            this.pnlAcoes.Controls.Add(this.btnPagamentoCliente);
            this.pnlAcoes.Controls.Add(this.btnAdicionarPedido);
            this.pnlAcoes.Controls.Add(this.btnDeletarPedido);
            this.pnlAcoes.Controls.Add(this.btnImportarXml);
            this.pnlAcoes.Controls.Add(this.chkColeta);
            this.pnlAcoes.Location = new System.Drawing.Point(3, 470);
            this.pnlAcoes.Name = "pnlAcoes";
            this.pnlAcoes.Size = new System.Drawing.Size(463, 121);
            this.pnlAcoes.TabIndex = 9;
            // 
            // btnAtribuirCliente
            // 
            this.btnAtribuirCliente.Location = new System.Drawing.Point(4, 6);
            this.btnAtribuirCliente.Name = "btnAtribuirCliente";
            this.btnAtribuirCliente.Size = new System.Drawing.Size(140, 30);
            this.btnAtribuirCliente.TabIndex = 0;
            this.btnAtribuirCliente.Text = "Atribuir Cliente";
            this.btnAtribuirCliente.UseVisualStyleBackColor = true;
            this.btnAtribuirCliente.Click += new System.EventHandler(this.btnAtribuirCliente_Click);
            // 
            // btnPagamentoCliente
            // 
            this.btnPagamentoCliente.Location = new System.Drawing.Point(160, 6);
            this.btnPagamentoCliente.Name = "btnPagamentoCliente";
            this.btnPagamentoCliente.Size = new System.Drawing.Size(140, 30);
            this.btnPagamentoCliente.TabIndex = 1;
            this.btnPagamentoCliente.Text = "Pgto. Cliente";
            this.btnPagamentoCliente.UseVisualStyleBackColor = true;
            this.btnPagamentoCliente.Click += new System.EventHandler(this.btnPagamentoCliente_Click);
            // 
            // btnAdicionarPedido
            // 
            this.btnAdicionarPedido.Location = new System.Drawing.Point(4, 43);
            this.btnAdicionarPedido.Name = "btnAdicionarPedido";
            this.btnAdicionarPedido.Size = new System.Drawing.Size(140, 30);
            this.btnAdicionarPedido.TabIndex = 2;
            this.btnAdicionarPedido.Text = "Adicionar Pedido";
            this.btnAdicionarPedido.UseVisualStyleBackColor = true;
            this.btnAdicionarPedido.Click += new System.EventHandler(this.btnAdicionarPedido_Click);
            // 
            // btnDeletarPedido
            // 
            this.btnDeletarPedido.Location = new System.Drawing.Point(160, 43);
            this.btnDeletarPedido.Name = "btnDeletarPedido";
            this.btnDeletarPedido.Size = new System.Drawing.Size(140, 30);
            this.btnDeletarPedido.TabIndex = 3;
            this.btnDeletarPedido.Text = "Deletar Pedido";
            this.btnDeletarPedido.UseVisualStyleBackColor = true;
            this.btnDeletarPedido.Click += new System.EventHandler(this.btnDeletarPedido_Click);
            // 
            // btnImportarXml
            // 
            this.btnImportarXml.Location = new System.Drawing.Point(4, 80);
            this.btnImportarXml.Name = "btnImportarXml";
            this.btnImportarXml.Size = new System.Drawing.Size(140, 30);
            this.btnImportarXml.TabIndex = 4;
            this.btnImportarXml.Text = "Importa XML";
            this.btnImportarXml.UseVisualStyleBackColor = true;
            this.btnImportarXml.Click += new System.EventHandler(this.btnImportarXml_Click);
            // 
            // chkColeta
            // 
            this.chkColeta.AutoSize = true;
            this.chkColeta.Location = new System.Drawing.Point(160, 87);
            this.chkColeta.Name = "chkColeta";
            this.chkColeta.Size = new System.Drawing.Size(56, 17);
            this.chkColeta.TabIndex = 5;
            this.chkColeta.Text = "Coleta";
            this.chkColeta.UseVisualStyleBackColor = true;
            this.chkColeta.CheckedChanged += new System.EventHandler(this.chkColeta_CheckedChanged);
            // 
            // gridItens
            // 
            this.gridItens.AllowUserToAddRows = false;
            this.gridItens.AllowUserToDeleteRows = false;
            this.gridItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaterial,
            this.colValor,
            this.colPeso,
            this.colTotal});
            this.gridItens.Location = new System.Drawing.Point(3, 240);
            this.gridItens.Name = "gridItens";
            this.gridItens.ReadOnly = true;
            this.gridItens.RowHeadersVisible = false;
            this.gridItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridItens.Size = new System.Drawing.Size(421, 203);
            this.gridItens.TabIndex = 8;
            // 
            // colMaterial
            // 
            this.colMaterial.HeaderText = "Material";
            this.colMaterial.Name = "colMaterial";
            this.colMaterial.ReadOnly = true;
            this.colMaterial.Width = 180;
            // 
            // colValor
            // 
            this.colValor.HeaderText = "Valor Kg";
            this.colValor.Name = "colValor";
            this.colValor.ReadOnly = true;
            this.colValor.Width = 90;
            // 
            // colPeso
            // 
            this.colPeso.HeaderText = "Peso";
            this.colPeso.Name = "colPeso";
            this.colPeso.ReadOnly = true;
            this.colPeso.Width = 90;
            // 
            // colTotal
            // 
            this.colTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.Location = new System.Drawing.Point(402, 119);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(60, 28);
            this.btnFinalizar.TabIndex = 4;
            this.btnFinalizar.Text = "✓";
            this.btnFinalizar.UseVisualStyleBackColor = true;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Location = new System.Drawing.Point(362, 117);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(34, 32);
            this.btnAdicionar.TabIndex = 3;
            this.btnAdicionar.Text = "+";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // txtPesoKg
            // 
            this.txtPesoKg.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPesoKg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesoKg.Location = new System.Drawing.Point(278, 115);
            this.txtPesoKg.Multiline = true;
            this.txtPesoKg.Name = "txtPesoKg";
            this.txtPesoKg.Size = new System.Drawing.Size(78, 32);
            this.txtPesoKg.TabIndex = 2;
            this.txtPesoKg.KeyDown += new System.Windows.Forms.KeyEventHandler(this.camposEntrada_KeyDown);
            // 
            // txtValorKg
            // 
            this.txtValorKg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValorKg.Location = new System.Drawing.Point(194, 115);
            this.txtValorKg.Multiline = true;
            this.txtValorKg.Name = "txtValorKg";
            this.txtValorKg.Size = new System.Drawing.Size(78, 32);
            this.txtValorKg.TabIndex = 1;
            this.txtValorKg.KeyDown += new System.Windows.Forms.KeyEventHandler(this.camposEntrada_KeyDown);
            // 
            // txtMaterial
            // 
            this.txtMaterial.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaterial.Location = new System.Drawing.Point(3, 115);
            this.txtMaterial.Multiline = true;
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(185, 32);
            this.txtMaterial.TabIndex = 0;
            this.txtMaterial.KeyDown += new System.Windows.Forms.KeyEventHandler(this.camposEntrada_KeyDown);
            // 
            // lblPesoKg
            // 
            this.lblPesoKg.AutoSize = true;
            this.lblPesoKg.Location = new System.Drawing.Point(302, 99);
            this.lblPesoKg.Name = "lblPesoKg";
            this.lblPesoKg.Size = new System.Drawing.Size(31, 13);
            this.lblPesoKg.TabIndex = 2;
            this.lblPesoKg.Text = "Peso";
            this.lblPesoKg.Click += new System.EventHandler(this.lblPesoKg_Click);
            // 
            // lblValorKg
            // 
            this.lblValorKg.AutoSize = true;
            this.lblValorKg.Location = new System.Drawing.Point(210, 99);
            this.lblValorKg.Name = "lblValorKg";
            this.lblValorKg.Size = new System.Drawing.Size(47, 13);
            this.lblValorKg.TabIndex = 1;
            this.lblValorKg.Text = "Valor Kg";
            // 
            // lblMaterial
            // 
            this.lblMaterial.AutoSize = true;
            this.lblMaterial.Location = new System.Drawing.Point(77, 99);
            this.lblMaterial.Name = "lblMaterial";
            this.lblMaterial.Size = new System.Drawing.Size(44, 13);
            this.lblMaterial.TabIndex = 0;
            this.lblMaterial.Text = "Material";
            this.lblMaterial.Click += new System.EventHandler(this.lblMaterial_Click);
            // 
            // pnlTotais
            // 
            this.pnlTotais.Controls.Add(this.lblTotalPeso);
            this.pnlTotais.Controls.Add(this.lblTotalPagar);
            this.pnlTotais.Location = new System.Drawing.Point(91, 584);
            this.pnlTotais.Name = "pnlTotais";
            this.pnlTotais.Size = new System.Drawing.Size(652, 63);
            this.pnlTotais.TabIndex = 2;
            // 
            // lblTotalPeso
            // 
            this.lblTotalPeso.AutoSize = true;
            this.lblTotalPeso.Location = new System.Drawing.Point(8, 23);
            this.lblTotalPeso.Name = "lblTotalPeso";
            this.lblTotalPeso.Size = new System.Drawing.Size(82, 13);
            this.lblTotalPeso.TabIndex = 0;
            this.lblTotalPeso.Text = "Peso Total (KG)";
            // 
            // lblTotalPagar
            // 
            this.lblTotalPagar.AutoSize = true;
            this.lblTotalPagar.Location = new System.Drawing.Point(520, 23);
            this.lblTotalPagar.Name = "lblTotalPagar";
            this.lblTotalPagar.Size = new System.Drawing.Size(75, 13);
            this.lblTotalPagar.TabIndex = 1;
            this.lblTotalPagar.Text = "Valor Total R$";
            // 
            // gridDetalhesPedido
            // 
            this.gridDetalhesPedido.AllowUserToAddRows = false;
            this.gridDetalhesPedido.AllowUserToDeleteRows = false;
            this.gridDetalhesPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalhesPedido.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDetMaterial,
            this.colDetValorKg,
            this.colDetPeso,
            this.colDetTotal});
            this.gridDetalhesPedido.Location = new System.Drawing.Point(218, 162);
            this.gridDetalhesPedido.Name = "gridDetalhesPedido";
            this.gridDetalhesPedido.ReadOnly = true;
            this.gridDetalhesPedido.RowHeadersVisible = false;
            this.gridDetalhesPedido.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalhesPedido.Size = new System.Drawing.Size(525, 394);
            this.gridDetalhesPedido.TabIndex = 1;
            // 
            // colDetMaterial
            // 
            this.colDetMaterial.HeaderText = "Material";
            this.colDetMaterial.Name = "colDetMaterial";
            this.colDetMaterial.ReadOnly = true;
            this.colDetMaterial.Width = 220;
            // 
            // colDetValorKg
            // 
            this.colDetValorKg.HeaderText = "Valor Kg";
            this.colDetValorKg.Name = "colDetValorKg";
            this.colDetValorKg.ReadOnly = true;
            this.colDetValorKg.Width = 120;
            // 
            // colDetPeso
            // 
            this.colDetPeso.HeaderText = "Peso";
            this.colDetPeso.Name = "colDetPeso";
            this.colDetPeso.ReadOnly = true;
            this.colDetPeso.Width = 120;
            // 
            // colDetTotal
            // 
            this.colDetTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDetTotal.HeaderText = "Valor Total";
            this.colDetTotal.Name = "colDetTotal";
            this.colDetTotal.ReadOnly = true;
            // 
            // gridPedidos
            // 
            this.gridPedidos.AllowUserToAddRows = false;
            this.gridPedidos.AllowUserToDeleteRows = false;
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPedidoNumero,
            this.colPedidoValor,
            this.colPedidoCliente});
            this.gridPedidos.Location = new System.Drawing.Point(218, 20);
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersVisible = false;
            this.gridPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPedidos.Size = new System.Drawing.Size(525, 136);
            this.gridPedidos.TabIndex = 0;
            this.gridPedidos.SelectionChanged += new System.EventHandler(this.gridPedidos_SelectionChanged);
            // 
            // colPedidoNumero
            // 
            this.colPedidoNumero.HeaderText = "Pedido";
            this.colPedidoNumero.Name = "colPedidoNumero";
            this.colPedidoNumero.ReadOnly = true;
            this.colPedidoNumero.Width = 120;
            // 
            // colPedidoValor
            // 
            this.colPedidoValor.HeaderText = "Valor";
            this.colPedidoValor.Name = "colPedidoValor";
            this.colPedidoValor.ReadOnly = true;
            this.colPedidoValor.Width = 180;
            // 
            // colPedidoCliente
            // 
            this.colPedidoCliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPedidoCliente.HeaderText = "Cliente";
            this.colPedidoCliente.Name = "colPedidoCliente";
            this.colPedidoCliente.ReadOnly = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1273, 680);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compras";
            this.pnlTop.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel1.PerformLayout();
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.pnlAcoes.ResumeLayout(false);
            this.pnlAcoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItens)).EndInit();
            this.pnlTotais.ResumeLayout(false);
            this.pnlTotais.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalhesPedido)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Label lblMaterial;
        private System.Windows.Forms.Label lblValorKg;
        private System.Windows.Forms.Label lblPesoKg;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.TextBox txtValorKg;
        private System.Windows.Forms.TextBox txtPesoKg;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.DataGridView gridItens;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.Panel pnlAcoes;
        private System.Windows.Forms.Button btnAtribuirCliente;
        private System.Windows.Forms.Button btnPagamentoCliente;
        private System.Windows.Forms.Button btnAdicionarPedido;
        private System.Windows.Forms.Button btnDeletarPedido;
        private System.Windows.Forms.Button btnImportarXml;
        private System.Windows.Forms.CheckBox chkColeta;
        private System.Windows.Forms.DataGridView gridPedidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedidoNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedidoValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedidoCliente;
        private System.Windows.Forms.DataGridView gridDetalhesPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetMaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetValorKg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetPeso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetTotal;
        private System.Windows.Forms.Panel pnlTotais;
        private System.Windows.Forms.Label lblTotalPeso;
        private System.Windows.Forms.Label lblTotalPagar;
    }
}
