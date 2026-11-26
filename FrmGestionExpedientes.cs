using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace SistemaExpedienteschorrillos
{
    public partial class FrmGestionExpedientes : Form
    {
        private TextBox txtBuscar;
        private Label lblTotal;
        private ComboBox cmbCriterioBuscar, cmbCriterioOrden, cmbMetodo;
        private DataGridView dgv;

        private const int MAX = 500;
        private const string ARCHIVO = "expedientes.dat";
        private Expediente[] expedientes = new Expediente[MAX];
        private int cantidad = 0;

        public FrmGestionExpedientes()
        {
            InitializeComponent();
            ConstruirFormulario();
            CargarArchivo();
            MostrarTodos();
        }

        private void ConstruirFormulario()
        {
            this.Text = "Gestión de Expedientes - Mesa de Partes";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 244, 248);

            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 55;
            pnlHeader.BackColor = Color.FromArgb(26, 115, 232);
            Label lblH = new Label();
            lblH.Text = "GESTIÓN DE EXPEDIENTES";
            lblH.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.Location = new Point(25, 15);
            lblH.AutoSize = true;
            pnlHeader.Controls.Add(lblH);

            Label lb1 = new Label();
            lb1.Text = "Buscar por:"; lb1.Location = new Point(30, 70); lb1.AutoSize = true;
            cmbCriterioBuscar = new ComboBox();
            cmbCriterioBuscar.Location = new Point(30, 92); cmbCriterioBuscar.Size = new Size(130, 25);
            cmbCriterioBuscar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCriterioBuscar.Items.Add("Código");
            cmbCriterioBuscar.Items.Add("DNI");
            cmbCriterioBuscar.Items.Add("Administrado");
            cmbCriterioBuscar.SelectedIndex = 0;

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(170, 92); txtBuscar.Size = new Size(190, 25);

            Button btnBuscar = new Button();
            btnBuscar.Text = "Buscar"; btnBuscar.Location = new Point(370, 89); btnBuscar.Size = new Size(85, 30);
            btnBuscar.BackColor = Color.FromArgb(26, 115, 232); btnBuscar.ForeColor = Color.White;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Click += btnBuscar_Click;

            Button btnTodos = new Button();
            btnTodos.Text = "Ver todos"; btnTodos.Location = new Point(462, 89); btnTodos.Size = new Size(85, 30);
            btnTodos.FlatStyle = FlatStyle.Flat; btnTodos.BackColor = Color.White;
            btnTodos.Click += btnTodos_Click;

            Label lb2 = new Label();
            lb2.Text = "Ordenar por / método:"; lb2.Location = new Point(580, 70); lb2.AutoSize = true;
            cmbCriterioOrden = new ComboBox();
            cmbCriterioOrden.Location = new Point(580, 92); cmbCriterioOrden.Size = new Size(110, 25);
            cmbCriterioOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCriterioOrden.Items.Add("Código");
            cmbCriterioOrden.Items.Add("Administrado");
            cmbCriterioOrden.Items.Add("Fecha");
            cmbCriterioOrden.SelectedIndex = 0;

            cmbMetodo = new ComboBox();
            cmbMetodo.Location = new Point(698, 92); cmbMetodo.Size = new Size(100, 25);
            cmbMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodo.Items.Add("Burbuja");
            cmbMetodo.Items.Add("Selección");
            cmbMetodo.SelectedIndex = 0;

            Button btnOrdenar = new Button();
            btnOrdenar.Text = "Ordenar"; btnOrdenar.Location = new Point(808, 89); btnOrdenar.Size = new Size(90, 30);
            btnOrdenar.BackColor = Color.FromArgb(40, 167, 69); btnOrdenar.ForeColor = Color.White;
            btnOrdenar.FlatStyle = FlatStyle.Flat;
            btnOrdenar.Click += btnOrdenar_Click;

            dgv = new DataGridView();
            dgv.Location = new Point(30, 135); dgv.Size = new Size(925, 310);
            dgv.BackgroundColor = Color.White;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Columns.Add("Codigo", "Código");
            dgv.Columns.Add("Dni", "DNI");
            dgv.Columns.Add("Nombres", "Nombres y Apellidos");
            dgv.Columns.Add("TipoDoc", "Tipo Documento");
            dgv.Columns.Add("Asunto", "Asunto");
            dgv.Columns.Add("Fecha", "Fecha");

            lblTotal = new Label();
            lblTotal.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTotal.Location = new Point(30, 460);
            lblTotal.AutoSize = true;

            Button btnNuevo = new Button();
            btnNuevo.Text = "Nuevo"; btnNuevo.Location = new Point(30, 500); btnNuevo.Size = new Size(120, 36);
            btnNuevo.BackColor = Color.FromArgb(40, 167, 69); btnNuevo.ForeColor = Color.White;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Click += btnNuevo_Click;

            Button btnModificar = new Button();
            btnModificar.Text = "Modificar"; btnModificar.Location = new Point(165, 500); btnModificar.Size = new Size(120, 36);
            btnModificar.BackColor = Color.FromArgb(255, 193, 7); btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Click += btnModificar_Click;

            Button btnEliminar = new Button();
            btnEliminar.Text = "Eliminar"; btnEliminar.Location = new Point(300, 500); btnEliminar.Size = new Size(120, 36);
            btnEliminar.BackColor = Color.FromArgb(220, 53, 69); btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Click += btnEliminar_Click;

            Button btnVolver = new Button();
            btnVolver.Text = "Volver al Menú"; btnVolver.Location = new Point(795, 500); btnVolver.Size = new Size(160, 36);
            btnVolver.BackColor = Color.FromArgb(108, 117, 125); btnVolver.ForeColor = Color.White;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Click += btnVolver_Click;

            this.Controls.Add(pnlHeader);
            this.Controls.Add(lb1); this.Controls.Add(cmbCriterioBuscar); this.Controls.Add(txtBuscar);
            this.Controls.Add(btnBuscar); this.Controls.Add(btnTodos);
            this.Controls.Add(lb2); this.Controls.Add(cmbCriterioOrden); this.Controls.Add(cmbMetodo); this.Controls.Add(btnOrdenar);
            this.Controls.Add(dgv);
            this.Controls.Add(lblTotal);
            this.Controls.Add(btnNuevo); this.Controls.Add(btnModificar);
            this.Controls.Add(btnEliminar); this.Controls.Add(btnVolver);
        }

        // ---------- ARCHIVO BINARIO ----------
        private void CargarArchivo()
        {
            cantidad = 0;
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ARCHIVO);
            if (!File.Exists(ruta)) return;
            try
            {
                FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read);
                BinaryReader br = new BinaryReader(fs);
                int n = br.ReadInt32();
                for (int i = 0; i < n && i < MAX; i++)
                {
                    expedientes[i].Codigo = br.ReadString();
                    expedientes[i].Dni = br.ReadString();
                    expedientes[i].Nombres = br.ReadString();
                    expedientes[i].TipoDoc = br.ReadString();
                    expedientes[i].Asunto = br.ReadString();
                    expedientes[i].Fecha = br.ReadString();
                    cantidad++;
                }
                br.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer expedientes.dat: " + ex.Message);
            }
        }

        private void GuardarArchivo()
        {
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ARCHIVO);
            try
            {
                FileStream fs = new FileStream(ruta, FileMode.Create, FileAccess.Write);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(cantidad);
                for (int i = 0; i < cantidad; i++)
                {
                    bw.Write(expedientes[i].Codigo);
                    bw.Write(expedientes[i].Dni);
                    bw.Write(expedientes[i].Nombres);
                    bw.Write(expedientes[i].TipoDoc);
                    bw.Write(expedientes[i].Asunto);
                    bw.Write(expedientes[i].Fecha);
                }
                bw.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar expedientes.dat: " + ex.Message);
            }
        }

        // ---------- MOSTRAR ----------
        private void AgregarFila(int i)
        {
            int fila = dgv.Rows.Add(expedientes[i].Codigo, expedientes[i].Dni, expedientes[i].Nombres,
                expedientes[i].TipoDoc, expedientes[i].Asunto, expedientes[i].Fecha);
            dgv.Rows[fila].Tag = i;   // posición real en el arreglo
        }

        private void MostrarTodos()
        {
            dgv.Rows.Clear();
            for (int i = 0; i < cantidad; i++)
            {
                AgregarFila(i);
            }
            lblTotal.Text = "Total de expedientes: " + ContarRecursivo(0);
        }

        private int PosicionSeleccionada()
        {
            if (dgv.SelectedRows.Count == 0) return -1;
            return (int)dgv.SelectedRows[0].Tag;
        }

        // ---------- BÚSQUEDA ----------
        // Recursividad: búsqueda por código
        private int BuscarCodigoRecursivo(string codigo, int indice)
        {
            if (indice >= cantidad) return -1;
            if (string.Equals(expedientes[indice].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                return indice;
            return BuscarCodigoRecursivo(codigo, indice + 1);
        }

        // Recursividad: contar expedientes
        private int ContarRecursivo(int indice)
        {
            if (indice >= cantidad) return 0;
            return 1 + ContarRecursivo(indice + 1);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            if (termino == "")
            {
                MessageBox.Show("Ingrese un valor para buscar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string criterio = cmbCriterioBuscar.SelectedItem.ToString();
            dgv.Rows.Clear();
            int encontrados = 0;

            if (criterio == "Código")
            {
                int pos = BuscarCodigoRecursivo(termino, 0);
                if (pos >= 0)
                {
                    AgregarFila(pos);
                    encontrados = 1;
                }
            }
            else
            {
                // Búsqueda secuencial
                for (int i = 0; i < cantidad; i++)
                {
                    bool coincide = false;
                    if (criterio == "DNI")
                        coincide = expedientes[i].Dni == termino;
                    else
                        coincide = expedientes[i].Nombres.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (coincide)
                    {
                        AgregarFila(i);
                        encontrados++;
                    }
                }
            }

            if (encontrados == 0)
            {
                MessageBox.Show("No se encontraron expedientes con ese criterio.", "Búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarTodos();
            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            MostrarTodos();
        }

        // ---------- ORDENAMIENTO ----------
        private int Comparar(string criterio, int a, int b)
        {
            if (criterio == "Administrado")
                return string.Compare(expedientes[a].Nombres, expedientes[b].Nombres, StringComparison.OrdinalIgnoreCase);

            if (criterio == "Fecha")
            {
                DateTime d1, d2;
                if (DateTime.TryParseExact(expedientes[a].Fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d1) &&
                    DateTime.TryParseExact(expedientes[b].Fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d2))
                    return d1.CompareTo(d2);
                return string.Compare(expedientes[a].Fecha, expedientes[b].Fecha, StringComparison.Ordinal);
            }

            return string.Compare(expedientes[a].Codigo, expedientes[b].Codigo, StringComparison.OrdinalIgnoreCase);
        }

        private void Intercambiar(int a, int b)
        {
            Expediente temp = expedientes[a];
            expedientes[a] = expedientes[b];
            expedientes[b] = temp;
        }

        private void OrdenarBurbuja(string criterio)
        {
            for (int i = 0; i < cantidad - 1; i++)
            {
                for (int j = 0; j < cantidad - 1 - i; j++)
                {
                    if (Comparar(criterio, j, j + 1) > 0)
                        Intercambiar(j, j + 1);
                }
            }
        }

        private void OrdenarSeleccion(string criterio)
        {
            for (int i = 0; i < cantidad - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < cantidad; j++)
                {
                    if (Comparar(criterio, j, min) < 0)
                        min = j;
                }
                if (min != i) Intercambiar(i, min);
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (cantidad <= 1) return;

            string criterio = cmbCriterioOrden.SelectedItem.ToString();
            string metodo = cmbMetodo.SelectedItem.ToString();

            if (metodo == "Burbuja") OrdenarBurbuja(criterio);
            else OrdenarSeleccion(criterio);

            GuardarArchivo();
            MostrarTodos();
            MessageBox.Show("Expedientes ordenados por " + criterio + " (método " + metodo + ").",
                "Ordenamiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- NUEVO / MODIFICAR / ELIMINAR ----------
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmRegistroExpedientes frm = new FrmRegistroExpedientes();
            frm.posModificar = -1;
            frm.ShowDialog();
            CargarArchivo();
            MostrarTodos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int pos = PosicionSeleccionada();
            if (pos < 0)
            {
                MessageBox.Show("Seleccione un expediente de la tabla.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmRegistroExpedientes frm = new FrmRegistroExpedientes();
            frm.posModificar = pos;
            frm.ShowDialog();
            CargarArchivo();
            MostrarTodos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int pos = PosicionSeleccionada();
            if (pos < 0)
            {
                MessageBox.Show("Seleccione un expediente de la tabla.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show("¿Eliminar el expediente " + expedientes[pos].Codigo + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            // Desplaza los elementos hacia la izquierda
            for (int i = pos; i < cantidad - 1; i++)
            {
                expedientes[i] = expedientes[i + 1];
            }
            cantidad--;
            expedientes[cantidad].Codigo = null;
            expedientes[cantidad].Dni = null;
            expedientes[cantidad].Nombres = null;
            expedientes[cantidad].TipoDoc = null;
            expedientes[cantidad].Asunto = null;
            expedientes[cantidad].Fecha = null;
            GuardarArchivo();
            MostrarTodos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}