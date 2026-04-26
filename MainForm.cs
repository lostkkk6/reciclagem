using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ReciclagemWinForms
{
    public partial class MainForm : Form
    {
        private readonly List<ItemReciclavel> itens = new List<ItemReciclavel>();
        private readonly List<PedidoReciclagem> pedidos = new List<PedidoReciclagem>();
        private readonly List<string> clientes = new List<string> { "Consumidor Final", "Cliente Balcão" };

        public MainForm()
        {
            InitializeComponent();
            AplicarTemaVisualImagem();
            txtPesoKg.Text = "1";
            txtValorKg.Text = "0,50";
            AtualizarTotais();

            Shown += (s, e) => AplicarBotoesArredondados();
            Resize += (s, e) => AplicarBotoesArredondados();
        }

        private void AplicarTemaVisualImagem()
        {
            var azulTopo = Color.FromArgb(5, 19, 166);
            var azulCabecalho = Color.FromArgb(26, 142, 255);

            BackColor = Color.Black;
            ForeColor = Color.Gainsboro;
            pnlTop.BackColor = azulTopo;
            lblTitulo.ForeColor = Color.White;
            btnFechar.BackColor = Color.FromArgb(25, 25, 25);
            btnFechar.ForeColor = Color.Gold;

            splitMain.Panel1.BackColor = Color.Black;
            splitMain.Panel2.BackColor = Color.Black;

            txtMaterial.BackColor = Color.FromArgb(12, 12, 70);
            txtMaterial.ForeColor = Color.White;
            txtValorKg.BackColor = Color.Black;
            txtValorKg.ForeColor = Color.White;
            txtPesoKg.BackColor = Color.Black;
            txtPesoKg.ForeColor = Color.White;

            EstilizarBotao(btnAdicionar, Color.FromArgb(0, 110, 70), Color.White, 16);
            EstilizarBotao(btnFinalizar, Color.FromArgb(18, 116, 44), Color.White, 10);
            EstilizarBotao(btnAtribuirCliente, Color.FromArgb(18, 18, 18), Color.WhiteSmoke, 8);
            EstilizarBotao(btnPagamentoCliente, Color.FromArgb(18, 18, 18), Color.WhiteSmoke, 8);
            EstilizarBotao(btnAdicionarPedido, Color.FromArgb(18, 18, 18), Color.WhiteSmoke, 8);
            EstilizarBotao(btnDeletarPedido, Color.FromArgb(18, 18, 18), Color.WhiteSmoke, 8);
            EstilizarBotao(btnImportarXml, Color.FromArgb(18, 18, 18), Color.WhiteSmoke, 8);

            ConfigurarGridVisual(gridItens, azulCabecalho);
            ConfigurarGridVisual(gridPedidos, azulCabecalho);
            ConfigurarGridVisual(gridDetalhesPedido, azulCabecalho);
        }

        private static void ConfigurarGridVisual(DataGridView grid, Color headerColor)
        {
            grid.BackgroundColor = Color.Black;
            grid.GridColor = Color.Silver;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.BackColor = Color.Black;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 40, 40);
        }

        private static void EstilizarBotao(Button botao, Color back, Color fore, int raio)
        {
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            botao.FlatAppearance.BorderSize = 1;
            botao.BackColor = back;
            botao.ForeColor = fore;
            botao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            botao.Tag = raio;
        }

        private void AplicarBotoesArredondados()
        {
            foreach (var botao in new[] { btnAdicionar, btnFinalizar, btnAtribuirCliente, btnPagamentoCliente, btnAdicionarPedido, btnDeletarPedido, btnImportarXml })
            {
                ArredondarBotao(botao, botao.Tag is int r ? r : 10);
            }
        }

        private static void ArredondarBotao(Button botao, int raio)
        {
            var rect = new Rectangle(0, 0, botao.Width, botao.Height);
            var path = new GraphicsPath();
            var d = raio * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            botao.Region = new Region(path);
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!TentarObterEntrada(out var pesoKg, out var valorKg)) return;

            itens.Add(new ItemReciclavel
            {
                Material = txtMaterial.Text.Trim(),
                PesoKg = pesoKg,
                ValorKg = valorKg,
                PesoDigitado = txtPesoKg.Text.Trim()
            });

            AtualizarGridItens();
            AtualizarTotais();
            LimparEntrada();
        }

        private bool TentarObterEntrada(out decimal pesoKg, out decimal valorKg)
        {
            pesoKg = 0;
            valorKg = 0;
            if (string.IsNullOrWhiteSpace(txtMaterial.Text)) return false;
            if (!TryParseNumeroLivre(txtPesoKg.Text, out pesoKg) || pesoKg <= 0) return false;
            if (!TryParseNumeroLivre(txtValorKg.Text, out valorKg) || valorKg < 0) return false;
            return true;
        }

        private static bool TryParseNumeroLivre(string texto, out decimal valor)
        {
            valor = 0;
            return decimal.TryParse((texto ?? "").Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        private void AtualizarGridItens()
        {
            gridItens.Rows.Clear();
            foreach (var item in itens)
            {
                gridItens.Rows.Add(item.Material, item.ValorKg.ToString("N2"), item.PesoDigitado, item.Total.ToString("N2"));
            }
        }

        private void AtualizarTotais()
        {
            lblTotalPeso.Text = $"Peso Total (KG): {itens.Sum(i => i.PesoKg):N2}";
            lblTotalPagar.Text = $"Valor Total R$: {itens.Sum(i => i.Total):N2}";
        }

        private void LimparEntrada()
        {
            txtMaterial.Clear();
            txtPesoKg.Text = "1";
            txtValorKg.Text = "0,50";
            txtMaterial.Focus();
        }

        private PedidoReciclagem CriarPedidoAtual()
        {
            return new PedidoReciclagem
            {
                Numero = pedidos.Count + 1,
                Cliente = "Sem cliente",
                MetodoPagamento = "Pendente",
                Coleta = chkColeta.Checked,
                Itens = itens.Select(i => i.Clone()).ToList()
            };
        }

        private void btnAdicionarPedido_Click(object sender, EventArgs e)
        {
            if (itens.Count == 0) return;
            pedidos.Add(CriarPedidoAtual());
            AtualizarGridPedidos();
            itens.Clear();
            AtualizarGridItens();
            AtualizarTotais();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            btnAdicionarPedido_Click(sender, e);
        }

        private void AtualizarGridPedidos()
        {
            gridPedidos.Rows.Clear();
            foreach (var pedido in pedidos)
            {
                gridPedidos.Rows.Add($"PED-{pedido.Numero:000}", pedido.Total.ToString("N2"), pedido.Cliente);
            }
            if (gridPedidos.Rows.Count > 0)
            {
                gridPedidos.Rows[gridPedidos.Rows.Count - 1].Selected = true;
                MostrarDetalhesPedido(gridPedidos.Rows.Count - 1);
            }
        }

        private void gridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow != null)
            {
                MostrarDetalhesPedido(gridPedidos.CurrentRow.Index);
            }
        }

        private void MostrarDetalhesPedido(int index)
        {
            if (index < 0 || index >= pedidos.Count) return;
            var pedido = pedidos[index];
            gridDetalhesPedido.Rows.Clear();
            foreach (var item in pedido.Itens)
            {
                gridDetalhesPedido.Rows.Add(item.Material, item.ValorKg.ToString("N2"), item.PesoDigitado, item.Total.ToString("N2"));
            }

            chkColeta.CheckedChanged -= chkColeta_CheckedChanged;
            chkColeta.Checked = pedido.Coleta;
            chkColeta.CheckedChanged += chkColeta_CheckedChanged;
        }

        private void btnAtribuirCliente_Click(object sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow == null) return;
            var cliente = SolicitarOpcaoCliente();
            if (string.IsNullOrWhiteSpace(cliente)) return;
            var index = gridPedidos.CurrentRow.Index;
            pedidos[index].Cliente = cliente;
            AtualizarGridPedidos();
            gridPedidos.Rows[index].Selected = true;
        }

        private string SolicitarOpcaoCliente()
        {
            var sugestoes = string.Join(", ", clientes);
            return SolicitarTexto("Atribuir Cliente", "Cliente (ex: " + sugestoes + "):");
        }

        private void btnPagamentoCliente_Click(object sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow == null) return;
            var metodo = SolicitarTexto("Pgto. Cliente", "Método (Dinheiro/PIX/Cartão):");
            if (string.IsNullOrWhiteSpace(metodo)) return;
            var index = gridPedidos.CurrentRow.Index;
            pedidos[index].MetodoPagamento = metodo.Trim();
            MessageBox.Show("Pagamento registrado: " + pedidos[index].MetodoPagamento, "Pgto. Cliente");
        }

        private void btnDeletarPedido_Click(object sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow == null) return;
            var index = gridPedidos.CurrentRow.Index;
            if (index < 0 || index >= pedidos.Count) return;
            pedidos.RemoveAt(index);
            AtualizarGridPedidos();
            gridDetalhesPedido.Rows.Clear();
        }

        private void btnImportarXml_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "Arquivos XML|*.xml" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ImportarItensDoXml(dlg.FileName);
                }
            }
        }

        private void ImportarItensDoXml(string caminho)
        {
            var doc = XDocument.Load(caminho);
            var detalhes = doc.Descendants().Where(x => x.Name.LocalName == "det");
            foreach (var det in detalhes)
            {
                var prod = det.Descendants().FirstOrDefault(x => x.Name.LocalName == "xProd")?.Value;
                var qCom = det.Descendants().FirstOrDefault(x => x.Name.LocalName == "qCom")?.Value;
                var vUnCom = det.Descendants().FirstOrDefault(x => x.Name.LocalName == "vUnCom")?.Value;
                if (string.IsNullOrWhiteSpace(prod) || !TryParseNumeroLivre(qCom, out var peso) || !TryParseNumeroLivre(vUnCom, out var valor))
                    continue;

                itens.Add(new ItemReciclavel { Material = prod, PesoKg = peso, ValorKg = valor, PesoDigitado = qCom });
            }

            AtualizarGridItens();
            AtualizarTotais();
        }

        private void chkColeta_CheckedChanged(object sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow == null) return;
            var index = gridPedidos.CurrentRow.Index;
            if (index < 0 || index >= pedidos.Count) return;
            pedidos[index].Coleta = chkColeta.Checked;
        }

        private static string SolicitarTexto(string titulo, string rotulo)
        {
            using (var form = new Form())
            using (var lbl = new Label())
            using (var txt = new TextBox())
            using (var ok = new Button())
            using (var cancel = new Button())
            {
                form.Text = titulo;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(390, 120);
                form.MinimizeBox = false;
                form.MaximizeBox = false;

                lbl.Text = rotulo;
                lbl.SetBounds(12, 12, 360, 18);
                txt.SetBounds(12, 35, 360, 22);
                ok.Text = "OK";
                ok.DialogResult = DialogResult.OK;
                ok.SetBounds(216, 75, 75, 28);
                cancel.Text = "Cancelar";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(297, 75, 75, 28);

                form.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
                form.AcceptButton = ok;
                form.CancelButton = cancel;
                return form.ShowDialog() == DialogResult.OK ? txt.Text : string.Empty;
            }
        }

        private void camposEntrada_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (ReferenceEquals(sender, txtMaterial)) txtValorKg.Focus();
            else if (ReferenceEquals(sender, txtValorKg)) txtPesoKg.Focus();
            else if (ReferenceEquals(sender, txtPesoKg)) gridItens.Focus();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private sealed class PedidoReciclagem
        {
            public int Numero { get; set; }
            public string Cliente { get; set; }
            public string MetodoPagamento { get; set; }
            public bool Coleta { get; set; }
            public List<ItemReciclavel> Itens { get; set; }
            public decimal Total => Itens.Sum(i => i.Total);
        }

        private sealed class ItemReciclavel
        {
            public string Material { get; set; }
            public decimal PesoKg { get; set; }
            public decimal ValorKg { get; set; }
            public string PesoDigitado { get; set; }
            public decimal Total => PesoKg * ValorKg;

            public ItemReciclavel Clone()
            {
                return new ItemReciclavel
                {
                    Material = Material,
                    PesoKg = PesoKg,
                    ValorKg = ValorKg,
                    PesoDigitado = PesoDigitado
                };
            }
        }

        private void lblMaterial_Click(object sender, EventArgs e)
        {

        }

        private void lblPesoKg_Click(object sender, EventArgs e)
        {

        }
    }
}
