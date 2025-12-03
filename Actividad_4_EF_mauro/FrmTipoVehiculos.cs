using System;
using System.Linq;
using System.Windows.Forms;

namespace Actividad_4_EF_mauro
{
    public partial class FrmTipoVehiculos : Form
    {
        // Instancia del contexto de la base de datos
        //ParkingEntities db = new ParkingEntities();

        public FrmTipoVehiculos()
        {
            InitializeComponent();

            Refrescar();
            dgv.ClearSelection();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarTipo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarTipo();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            BorrarTipo();
        }

        private void tsbAñadir_Click(object sender, EventArgs e)
        {
            AgregarTipo();
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            EditarTipo();
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            BorrarTipo();
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }


        private void AgregarTipo()
        {
            using (var db = new ParkingEntities())
            {
                // Utilizo Lazy Loading y Proxy Creation deshabilitados
                // para evitar problemas que me estaban surgiendo.
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                // Validar la tarifa como decimal
                decimal tarifa;
                if (!decimal.TryParse(txtTarifa.Text, out tarifa))
                {
                    MessageBox.Show("La tarifa debe ser un número decimal válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear un nuevo objeto TiposVehiculo
                TiposVehiculo newType = new TiposVehiculo
                {
                    Nombre = txtNombre.Text,
                    TarifaHora = tarifa,
                };

                // Verificar si ya existe un tipo de vehículo con el mismo nombre
                if (db.TiposVehiculo.Any(t => t.Nombre == txtNombre.Text))
                {
                    MessageBox.Show("Ya existe un tipo de vehículo con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Agregar el nuevo tipo de vehículo a la base de datos
                db.TiposVehiculo.Add(newType);
                db.SaveChanges();
                Refrescar();
                LimpiarCampos();
            }
        }

        private void EditarTipo()
        {
            using (var db = new ParkingEntities())
            {
                // Utilizo Lazy Loading y Proxy Creation deshabilitados
                // para evitar problemas que me estaban surgiendo.
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                // Verificar que se haya seleccionado una fila en el DataGridView
                if (dgv.CurrentRow == null)
                {
                    MessageBox.Show("Debe seleccionar un tipo de vehículo para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Obtener el objeto TiposVehiculo seleccionado
                TiposVehiculo selec = (TiposVehiculo)dgv.CurrentRow.DataBoundItem;

                // Validar la tarifa como decimal
                if (!decimal.TryParse(txtTarifa.Text, out var tarifa))
                {
                    MessageBox.Show("La tarifa debe ser un número decimal válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Buscar el tipo de vehículo en la base de datos y actualizar sus propiedades
                try
                {
                    // Buscar el tipo de vehículo en la base de datos
                    var tipoSelec = db.TiposVehiculo.Find(selec.Id);
                    if (tipoSelec == null)
                    {
                        MessageBox.Show("No se encontró el tipo de vehículo en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    tipoSelec.Nombre = txtNombre.Text;
                    tipoSelec.TarifaHora = tarifa;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al editar el tipo de vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Guardar los cambios en la base de datos
                db.SaveChanges();
                Refrescar();
                LimpiarCampos();
            }
        }

        private void BorrarTipo()
        {
            using (var db = new ParkingEntities())
            {
                // Utilizo Lazy Loading y Proxy Creation deshabilitados
                // para evitar problemas que me estaban surgiendo.
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                // Verificar que se haya seleccionado una fila en el DataGridView
                try
                {
                    if (dgv.CurrentRow == null)
                    {
                        MessageBox.Show("Debe seleccionar un tipo de vehículo para borrar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Obtener el Id del tipo de vehículo seleccionado
                    int.TryParse(dgv.CurrentRow.Cells[0].Value.ToString(), out int idType);

                    // Buscar el tipo de vehículo en la base de datos
                    var tipoSelec = db.TiposVehiculo.Find(idType);
                    if (tipoSelec == null)
                    {
                        MessageBox.Show("No se encontró el tipo de vehículo en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Intentar eliminar el tipo de vehículo
                    try
                    {
                        db.TiposVehiculo.Remove(tipoSelec);
                        db.SaveChanges();
                    }
                    catch
                    {
                        MessageBox.Show("Esta categoria contiene vehiculos. \nPruebe en borrar todos los vehiculos de esta categoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    Refrescar();
                    LimpiarCampos();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al borrar el tipo de vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Refrescar()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                var categoria = db.TiposVehiculo.ToList();
                dgv.DataSource = categoria;

                // Ocultar la columna de la tabla,
                // utilizando el nombre de la propiedad de la tabla relacionada
                var col = dgv.Columns["Vehiculos"].Visible = false;
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtTarifa.Text = "";
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Al hacer click en una fila del DataGridView,
            //llena los campos de texto con los datos de la fila seleccionada.
            if (e.RowIndex < 0) return;

            TiposVehiculo selec = (TiposVehiculo)dgv.Rows[e.RowIndex].DataBoundItem;

            txtNombre.Text = selec.Nombre;
            txtTarifa.Text = selec.TarifaHora.ToString();
        }


    }
}
