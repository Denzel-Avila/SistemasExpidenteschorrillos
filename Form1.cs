using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaExpedienteschorrillos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConstruirMenuPrincipal();
        }

        private void ConstruirMenuPrincipal()
        {
            this.Text = "Sistema de Mesa de Partes - Municipalidad de Chorrillos";
            this.Size = new Size(850, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 244, 248);

            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = Color.FromArgb(26, 115, 232);

            Label lblHeader = new Label();
            lblHeader.Text = "MESA DE PARTES - MUNICIPALIDAD DE CHORRILLOS";
            lblHeader.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(25, 22);
            lblHeader.AutoSize = true;
            pnlHeader.Controls.Add(lblHeader);

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Seleccione un módulo para continuar:";
            lblSubtitulo.Font = new Font("Segoe UI", 12);
            lblSubtitulo.Location = new Point(40, 105);
            lblSubtitulo.AutoSize = true;

            Button btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Expediente";
            btnRegistrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRegistrar.BackColor = Color.White;
            btnRegistrar.ForeColor = Color.FromArgb(26, 115, 232);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderColor = Color.FromArgb(26, 115, 232);
            btnRegistrar.FlatAppearance.BorderSize = 2;
            btnRegistrar.Location = new Point(40, 160);
            btnRegistrar.Size = new Size(240, 110);
            btnRegistrar.Click += btnRegistrar_Click;

            Button btnGestionar = new Button();
            btnGestionar.Text = "Gestionar Expedientes\n(Buscar, Ordenar, Modificar, Eliminar)";
            btnGestionar.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnGestionar.BackColor = Color.White;
            btnGestionar.FlatStyle = FlatStyle.Flat;
            btnGestionar.FlatAppearance.BorderColor = Color.FromArgb(180, 185, 195);
            btnGestionar.FlatAppearance.BorderSize = 2;
            btnGestionar.Location = new Point(305, 160);
            btnGestionar.Size = new Size(240, 110);
            btnGestionar.Click += btnGestionar_Click;

            Button btnCerrarSesion = new Button();
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Font = new Font("Segoe UI", 9.5f);
            btnCerrarSesion.BackColor = Color.FromArgb(220, 53, 69);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.Location = new Point(40, 320);
            btnCerrarSesion.Size = new Size(150, 38);
            btnCerrarSesion.Click += btnCerrarSesion_Click;

            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblSubtitulo);
            this.Controls.Add(btnRegistrar);
            this.Controls.Add(btnGestionar);
            this.Controls.Add(btnCerrarSesion);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            FrmRegistroExpedientes frm = new FrmRegistroExpedientes();
            frm.posModificar = -1;   // -1 = registrar uno nuevo
            frm.ShowDialog();
        }

        private void btnGestionar_Click(object sender, EventArgs e)
        {
            FrmGestionExpedientes frm = new FrmGestionExpedientes();
            frm.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Close();   // FrmLogin vuelve a mostrarse
        }
    }
}