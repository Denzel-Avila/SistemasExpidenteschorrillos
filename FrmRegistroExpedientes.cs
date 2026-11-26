using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SistemaExpedienteschorrillos
{
    public partial class FrmRegistroExpedientes : Form
    {
        // -1 = registrar uno nuevo; 0 o mayor = modificar el expediente en esa posición
        public int posModificar = -1;

        private Label lblCodigo, lblFecha;
        private TextBox txtDni, txtNombres, txtAsunto;
        private ComboBox cmbTipo;
        private Button btnGuardar, btnCancelar;

        private const int MAX = 500;
        private const string ARCHIVO = "expedientes.dat";
        private Expediente[] expedientes = new Expediente[MAX];
        private int cantidad = 0;

        public FrmRegistroExpedientes()
        {
            InitializeComponent();
            ConstruirFormulario();
            this.Load += FrmRegistroExpedientes_Load;
        }

        private void ConstruirFormulario()
        {
            this.Text = "Registro de Expedientes";
            this.Size = new Size(560, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 55;
            pnlHeader.BackColor = Color.FromArgb(26, 115, 232);
            Label lblH = new Label();
            lblH.Text = "REGISTRO DE EXPEDIENTE";
            lblH.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.Location = new Point(20, 15);
            lblH.AutoSize = true;
            pnlHeader.Controls.Add(lblH);

            lblCodigo = new Label();
            lblCodigo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCodigo.Location = new Point(30, 70);
            lblCodigo.AutoSize = true;

            lblFecha = new Label();
            lblFecha.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFecha.Location = new Point(30, 95);
            lblFecha.AutoSize = true;

            Label l1 = new Label();
            l1.Text = "DNI (8 dígitos):"; l1.Location = new Point(30, 130); l1.AutoSize = true;
            txtDni = new TextBox();
            txtDni.Location = new Point(30, 153); txtDni.Size = new Size(200, 25); txtDni.MaxLength = 8;
            txtDni.KeyPress += SoloNumeros_KeyPress;

            Label l2 = new Label();
            l2.Text = "Nombres y apellidos:"; l2.Location = new Point(30, 190); l2.AutoSize = true;
            txtNombres = new TextBox();
            txtNombres.Location = new Point(30, 213); txtNombres.Size = new Size(480, 25); txtNombres.MaxLength = 60;

            Label l3 = new Label();
            l3.Text = "Tipo de documento:"; l3.Location = new Point(30, 250); l3.AutoSize = true;
            cmbTipo = new ComboBox();
            cmbTipo.Location = new Point(30, 273); cmbTipo.Size = new Size(240, 25);
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.Add("Solicitud");
            cmbTipo.Items.Add("Carta");
            cmbTipo.Items.Add("Oficio");
            cmbTipo.Items.Add("Memorial");
            cmbTipo.Items.Add("Informe");
            cmbTipo.Items.Add("Reclamo");
            cmbTipo.SelectedIndex = 0;

            Label l4 = new Label();
            l4.Text = "Asunto (mínimo 5 caracteres):"; l4.Location = new Point(30, 310); l4.AutoSize = true;
            txtAsunto = new TextBox();
            txtAsunto.Location = new Point(30, 333); txtAsunto.Size = new Size(480, 25); txtAsunto.MaxLength = 100;

            btnGuardar = new Button();
            btnGuardar.Text = "Registrar";
            btnGuardar.BackColor = Color.FromArgb(40, 167, 69);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Location = new Point(30, 395); btnGuardar.Size = new Size(160, 38);
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Location = new Point(350, 395); btnCancelar.Size = new Size(160, 38);
            btnCancelar.Click += btnCancelar_Click;

            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblCodigo);
            this.Controls.Add(lblFecha);
            this.Controls.Add(l1); this.Controls.Add(txtDni);
            this.Controls.Add(l2); this.Controls.Add(txtNombres);
            this.Controls.Add(l3); this.Controls.Add(cmbTipo);
            this.Controls.Add(l4); this.Controls.Add(txtAsunto);
            this.Controls.Add(btnGuardar); this.Controls.Add(btnCancelar);
        }

        private void FrmRegistroExpedientes_Load(object sender, EventArgs e)
        {
            CargarArchivo();

            if (posModificar >= 0 && posModificar < cantidad)
            {
                // Modo modificar: se muestran los datos actuales
                this.Text = "Modificar Expediente";
                btnGuardar.Text = "Guardar cambios";
                lblCodigo.Text = "Código: " + expedientes[posModificar].Codigo;
                lblFecha.Text = "Fecha: " + expedientes[posModificar].Fecha;
                txtDni.Text = expedientes[posModificar].Dni;
                txtNombres.Text = expedientes[posModificar].Nombres;
                cmbTipo.SelectedItem = expedientes[posModificar].TipoDoc;
                txtAsunto.Text = expedientes[posModificar].Asunto;
            }
            else
            {
                posModificar = -1;
                lblCodigo.Text = "Código: " + GenerarCodigo();
                lblFecha.Text = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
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

        // Código correlativo: EXP-2026-001 (no se repite)
        private string GenerarCodigo()
        {
            int anio = DateTime.Now.Year;
            int max = 0;
            for (int i = 0; i < cantidad; i++)
            {
                string[] partes = expedientes[i].Codigo.Split('-');
                int n;
                if (partes.Length == 3 && partes[1] == anio.ToString() && int.TryParse(partes[2], out n))
                {
                    if (n > max) max = n;
                }
            }
            return "EXP-" + anio + "-" + (max + 1).ToString("D3");
        }

        // Valida carácter por carácter: solo letras y espacios
        private bool SoloLetras(string texto)
        {
            for (int i = 0; i < texto.Length; i++)
            {
                if (!char.IsLetter(texto[i]) && texto[i] != ' ') return false;
            }
            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            string nombres = txtNombres.Text.Trim();
            string asunto = txtAsunto.Text.Trim();

            // Decisión 1: datos obligatorios completos
            if (dni == "" || nombres == "" || asunto == "")
            {
                MessageBox.Show("Complete todos los campos.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Decisión 2: DNI de 8 dígitos numéricos
            if (dni.Length != 8)
            {
                MessageBox.Show("DNI inválido: debe tener 8 dígitos.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDni.Focus();
                return;
            }
            // Decisión 3: nombres solo letras y asunto de al menos 5 caracteres
            if (!SoloLetras(nombres) || asunto.Length < 5)
            {
                MessageBox.Show("Datos no válidos: los nombres solo deben tener letras y el asunto, mínimo 5 caracteres.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Limpieza de cadenas
            while (nombres.Contains("  "))
            {
                nombres = nombres.Replace("  ", " ");
            }
            nombres = nombres.ToUpper();

            if (posModificar >= 0)
            {
                expedientes[posModificar].Dni = dni;
                expedientes[posModificar].Nombres = nombres;
                expedientes[posModificar].TipoDoc = cmbTipo.SelectedItem.ToString();
                expedientes[posModificar].Asunto = asunto;
                GuardarArchivo();
                MessageBox.Show("Expediente modificado correctamente.", "Modificar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }

            if (cantidad >= MAX)
            {
                MessageBox.Show("Se alcanzó la capacidad máxima de expedientes.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            expedientes[cantidad].Codigo = GenerarCodigo();
            expedientes[cantidad].Dni = dni;
            expedientes[cantidad].Nombres = nombres;
            expedientes[cantidad].TipoDoc = cmbTipo.SelectedItem.ToString();
            expedientes[cantidad].Asunto = asunto;
            expedientes[cantidad].Fecha = DateTime.Now.ToString("dd/MM/yyyy");
            string codigo = expedientes[cantidad].Codigo;
            cantidad++;
            GuardarArchivo();

            MessageBox.Show("Expediente registrado con código " + codigo, "Registro exitoso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtDni.Clear(); txtNombres.Clear(); txtAsunto.Clear();
            cmbTipo.SelectedIndex = 0;
            lblCodigo.Text = "Código: " + GenerarCodigo();
            txtDni.Focus();
        }
    }
}