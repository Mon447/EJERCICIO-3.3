using System;
using System.Linq;
using System.Windows.Forms;

namespace EJERCICIO_3._3
{
    public partial class Form1 : Form
    {
        private Acceso _Acceso;

        public Form1()
        {
            InitializeComponent();
            _Acceso = new Acceso();
        }

        private void ActualizarListasUI()
        {
            lstRegistrados.Items.Clear();
            foreach (var usuario in _Acceso.UsuariosRegistrados.OrderBy(u => u))
            {
                lstRegistrados.Items.Add(usuario);
            }

            lstAsistentes.Items.Clear();
            foreach (var usuario in _Acceso.UsuariosEnEvento.OrderBy(u => u))
            {
                lstAsistentes.Items.Add(usuario);
            }
        }

        private void btnAgregarRegistrado_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreEntrada.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("INTRODUCE UN NOMBRE.");
                return;
            }

            if (_Acceso.AgregarRegistrado(nombre))
            {
                txtNombreEntrada.Clear();
                ActualizarListasUI();
            }
            else
            {
                MessageBox.Show($"'{nombre}' YA SE ENCUENTRA EN LA LISTA DE REGISTRADOS.");
            }
        }
        private void btnAgregarAsistente_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreEntrada.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("INTRODUCE UN NOMBRE.");
                return;
            }

            if (_Acceso.AgregarAsistente(nombre))
            {
                txtNombreEntrada.Clear();
                ActualizarListasUI();
            }
            else
            {
                MessageBox.Show($"'{nombre}' YA SE ENCUENTRA EN LA LISTA DE ASISTENTES.");
            }
        }

        private void btnAsistentes_Click(object sender, EventArgs e)
        {
            int total = _Acceso.ObtenerTotalAsistentes();
            lblResultadoConteo.Text = $"TOTAL ASISTENTES: {total}";

            lstResultadoConsulta.Items.Clear();
            foreach (var usuario in _Acceso.UsuariosEnEvento.OrderBy(u => u))
            {
                lstResultadoConsulta.Items.Add(usuario);
            }
        }

        private void btnNoRegistrados_Click(object sender, EventArgs e)
        {
            var noRegistrados = _Acceso.ObtenerNoRegistradosQueAsistieron();
            lblResultadoConteo.Text = $"ENTRARON SIN REGISTRARSE: {noRegistrados.Count}";

            lstResultadoConsulta.Items.Clear();
            foreach (var usuario in noRegistrados.OrderBy(u => u))
            {
                lstResultadoConsulta.Items.Add(usuario);
            }
        }

        private void btnAusentes_Click(object sender, EventArgs e)
        {
            var ausentes = _Acceso.ObtenerRegistradosQueNoAsistieron();
            lblResultadoConteo.Text = $"REGISTRADOS AUSENTES: {ausentes.Count}";

            lstResultadoConsulta.Items.Clear();
            foreach (var usuario in ausentes.OrderBy(u => u))
            {
                lstResultadoConsulta.Items.Add(usuario);
            }
        }
    }
}
