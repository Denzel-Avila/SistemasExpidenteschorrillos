using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SistemaExpedienteschorrillos
{
    public partial class FrmLogin : Form
    {
        private Panel pnlCard;
        private PictureBox picLogo;
        private Label lblSubtitulo, lblUsuario, lblPassword;
        private TextBox txtUsuario, txtPassword;
        private Button btnIngresar, btnSalir;

        // Arreglo de estructuras
        private Usuario[] usuarios = new Usuario[50];
        private int cantidadUsuarios = 0;

        private int intentosFallidos = 0;
        private const int MAX_INTENTOS = 3;
        private const string ARCHIVO_USUARIOS = "usuarios.dat";

        public FrmLogin()
        {
            InitializeComponent();
            ConstruirInterfaz();
            CargarUsuarios();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Acceso al Sistema - Mesa de Partes Chorrillos";
            this.Size = new Size(860, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            pnlCard = new Panel();
            pnlCard.Size = new Size(390, 490);
            pnlCard.BackColor = Color.White;
            pnlCard.Left = (this.ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (this.ClientSize.Height - pnlCard.Height) / 2;

            picLogo = new PictureBox();
            picLogo.Size = new Size(210, 120);
            picLogo.Location = new Point((pnlCard.Width - 210) / 2, 22);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.White;
            CargarLogo();

            lblSubtitulo = new Label();
            lblSubtitulo.Text = "Mesa de Partes • Acceder a tu cuenta";
            lblSubtitulo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.FromArgb(25, 45, 75);
            lblSubtitulo.AutoSize = false;
            lblSubtitulo.Size = new Size(330, 30);
            lblSubtitulo.Location = new Point(30, 152);
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblUsuario = new Label();
            lblUsuario.Text = "Usuario";
            lblUsuario.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblUsuario.Location = new Point(40, 198);
            lblUsuario.AutoSize = true;

            txtUsuario = new TextBox();
            txtUsuario.Font = new Font("Segoe UI", 11);
            txtUsuario.Location = new Point(40, 222);
            txtUsuario.Size = new Size(310, 32);
            txtUsuario.MaxLength = 30;

            lblPassword = new Label();
            lblPassword.Text = "Contraseña";
            lblPassword.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblPassword.Location = new Point(40, 268);
            lblPassword.AutoSize = true;

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.Location = new Point(40, 292);
            txtPassword.Size = new Size(310, 32);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 30;

            btnIngresar = new Button();
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnIngresar.BackColor = Color.FromArgb(0, 102, 168);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Location = new Point(40, 350);
            btnIngresar.Size = new Size(310, 42);
            btnIngresar.Click += btnIngresar_Click;

            btnSalir = new Button();
            btnSalir.Text = "Salir";
            btnSalir.Font = new Font("Segoe UI", 9.5f);
            btnSalir.BackColor = Color.FromArgb(245, 247, 250);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Location = new Point(40, 405);
            btnSalir.Size = new Size(310, 36);
            btnSalir.Click += btnSalir_Click;

            this.AcceptButton = btnIngresar;

            pnlCard.Controls.Add(picLogo);
            pnlCard.Controls.Add(lblSubtitulo);
            pnlCard.Controls.Add(lblUsuario);
            pnlCard.Controls.Add(txtUsuario);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(btnIngresar);
            pnlCard.Controls.Add(btnSalir);
            this.Controls.Add(pnlCard);
        }

        private void CargarLogo()
        {
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo_chorrillos.png");
            if (File.Exists(ruta))
            {
                FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read);
                picLogo.Image = Image.FromStream(fs);
                fs.Close();
            }
        }

        // ---------- ARCHIVO BINARIO DE USUARIOS ----------
        private void GuardarUsuarios()
        {
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ARCHIVO_USUARIOS);
            FileStream fs = new FileStream(ruta, FileMode.Create, FileAccess.Write);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(cantidadUsuarios);
            for (int i = 0; i < cantidadUsuarios; i++)
            {
                bw.Write(usuarios[i].Nombre);
                bw.Write(usuarios[i].Clave);
                bw.Write(usuarios[i].Rol);
            }
            bw.Close();
            fs.Close();
        }

        private void CargarUsuarios()
        {
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ARCHIVO_USUARIOS);
            try
            {
                if (!File.Exists(ruta))
                {
                    usuarios[0].Nombre = "admin"; usuarios[0].Clave = "1234"; usuarios[0].Rol = "Administrador";
                    usuarios[1].Nombre = "mesa"; usuarios[1].Clave = "5678"; usuarios[1].Rol = "Mesa de Partes";
                    usuarios[2].Nombre = "jefe"; usuarios[2].Clave = "abcd"; usuarios[2].Rol = "Supervisor";
                    cantidadUsuarios = 3;
                    GuardarUsuarios();
                    return;
                }

                FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read);
                BinaryReader br = new BinaryReader(fs);
                cantidadUsuarios = br.ReadInt32();
                for (int i = 0; i < cantidadUsuarios && i < usuarios.Length; i++)
                {
                    usuarios[i].Nombre = br.ReadString();
                    usuarios[i].Clave = br.ReadString();
                    usuarios[i].Rol = br.ReadString();
                }
                br.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo leer el archivo de usuarios: " + ex.Message,
                    "Error de archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Búsqueda secuencial: devuelve la posición o -1
        private int ValidarCredenciales(string usuario, string clave)
        {
            for (int i = 0; i < cantidadUsuarios; i++)
            {
                if (string.Equals(usuarios[i].Nombre, usuario, StringComparison.OrdinalIgnoreCase)
                    && usuarios[i].Clave == clave)
                {
                    return i;
                }
            }
            return -1;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtPassword.Text.Trim();

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Complete usuario y contraseña.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int pos = ValidarCredenciales(usuario, clave);

            if (pos >= 0)
            {
                intentosFallidos = 0;
                MessageBox.Show("Bienvenido, " + usuarios[pos].Nombre + " (" + usuarios[pos].Rol + ")",
                    "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                Form1 principal = new Form1();
                principal.ShowDialog();   // al cerrar sesión se vuelve al login
                txtUsuario.Clear();
                txtPassword.Clear();
                this.Show();
                txtUsuario.Focus();
            }
            else
            {
                intentosFallidos++;
                int restantes = MAX_INTENTOS - intentosFallidos;

                if (restantes <= 0)
                {
                    MessageBox.Show("Superó el máximo de 3 intentos. El sistema se cerrará.",
                        "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.Exit();
                    return;
                }

                MessageBox.Show("Usuario o contraseña incorrectos. Intentos restantes: " + restantes,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}