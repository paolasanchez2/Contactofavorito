using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appTestPOO
{
    public partial class frmAgenda : Form
    {
        private Agenda agenda;

        public frmAgenda()
        {
            InitializeComponent();
            agenda = new Agenda();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                Contacto nuevoContacto = new Contacto(
                  txtNombre.Text.Trim(),
                  txtTelefono.Text.Trim(),
                  txtEmail.Text.Trim(),
                  dtpFechaNacimiento.Value
                );

                agenda.AgregarContacto(nuevoContacto);
                ActualizarListaContactos();
                LimpiarCampos();
                MessageBox.Show("Contacto agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar contacto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstContactos.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un contacto de la lista para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int indiceSeleccionado = lstContactos.SelectedIndex;
                Contacto contactoSeleccionado = agenda.Contactos[indiceSeleccionado];

                DialogResult resultado = MessageBox.Show(
                  $"¿Está seguro de eliminar el contacto '{contactoSeleccionado.Nombre}'?",
                  "Confirmar eliminación",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    agenda.EliminarContacto(contactoSeleccionado);
                    ActualizarListaContactos();
                    MessageBox.Show("Contacto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar contacto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    MessageBox.Show("Ingrese un nombre para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBuscar.Focus();
                    return;
                }

                Contacto encontrado = agenda.BuscarContacto(txtBuscar.Text.Trim());

                if (encontrado != null)
                {
                    lstContactos.Items.Clear();
                    lstContactos.Items.Add(encontrado.ToString());
                    MessageBox.Show("Contacto encontrado.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún contacto con el nombre '{txtBuscar.Text}'.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar contacto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            ActualizarListaContactos();
            txtBuscar.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void ActualizarListaContactos()
        {
            lstContactos.Items.Clear();

            if (agenda.Contactos.Count == 0)
            {
                lstContactos.Items.Add("No hay contactos en la agenda.");
                return;
            }

            foreach (var contacto in agenda.Contactos)
            {
                lstContactos.Items.Add(contacto.ToString());
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFechaNacimiento.Value = DateTime.Now;
            txtNombre.Focus();
        }

        private void frmAgenda_Load(object sender, EventArgs e)
        {

        }

        private void btnFavorito_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstContactos.SelectedIndex == -1 || agenda.Contactos.Count == 0)
                {
                    MessageBox.Show("Por favor, seleccione un contacto de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                
                int indiceSeleccionado = lstContactos.SelectedIndex;
                Contacto contacto = agenda.Contactos[indiceSeleccionado];

                
                contacto.EsFavorito = !contacto.EsFavorito;

                
                string mensaje = contacto.EsFavorito ? "añadido a favoritos ⭐" : "quitado de favoritos";
                MessageBox.Show($"Contacto '{contacto.Nombre}' {mensaje}.", "Favoritos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                ActualizarListaContactos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

