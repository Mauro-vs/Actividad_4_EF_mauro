using System;
using System.Linq;
using System.Windows.Forms;

namespace Actividad_4_EF_mauro
{
    public partial class FrmVehiculo : Form
    {
        // Instancia del contexto de la base de datos
        //ParkingEntities db = new ParkingEntities();
        public FrmVehiculo()
        {
            InitializeComponent();
            actualizarComboBox();
            Refrescar();
        }

        private void tsbAñadir_Click(object sender, EventArgs e)
        {
            AgregarVehiculo();
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            EditarVehiculo();
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            BorrarVehiculo();
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarVehiculo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarVehiculo();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            BorrarVehiculo();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarVehiculo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtFiltrar.Enabled = true;
        }

        private void AgregarVehiculo()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;
                if (string.IsNullOrEmpty(txtMatricula.Text) ||
                    string.IsNullOrEmpty(txtMarca.Text) ||
                    string.IsNullOrEmpty(txtModelo.Text) ||
                    cmbCategoria.SelectedIndex == -1)
                {
                    MessageBox.Show("Todos los campos son obligatorios.");
                    return;
                }
                String matricula = txtMatricula.Text.ToUpper();
                String marca = txtMarca.Text;
                String modelo = txtModelo.Text;

                // Validar campos obligatorios
                if (cmbCategoria.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una categoría.");
                    return;
                }

                // Obtener el ID de la categoría seleccionada
                int idCategoria = (int)cmbCategoria.SelectedValue;

                // Verificar matricula duplicada
                if (db.Vehiculos.Any(v => v.Matricula == matricula))
                {
                    MessageBox.Show("Ya existe un coche con esa matrícula.");
                    return;
                }

                // Crear el vehículo SIN pasar el objeto categoria
                Vehiculos newCar = new Vehiculos
                {
                    Matricula = matricula,
                    Marca = marca,
                    Modelo = modelo,
                    TipoVehiculoId = idCategoria
                };

                // Agregar el nuevo vehículo a la base de datos
                db.Vehiculos.Add(newCar);
                db.SaveChanges();

                Refrescar();
                LimpiarCampos();
            }
        }


        private void EditarVehiculo()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;
                try
                {
                    // Verificar si hay una fila seleccionada
                    if (dgv.CurrentRow == null)
                    {
                        MessageBox.Show("Debe seleccionar un tipo de vehículo para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    Vehiculos selec = (Vehiculos)dgv.CurrentRow.DataBoundItem;


                    // Buscar el vehículo en la base de datos
                    var carSelec = db.Vehiculos.Find(selec.Id);
                    carSelec.Marca = selec.Marca;
                    carSelec.Modelo = selec.Modelo;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al editar el vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                db.SaveChanges();
                Refrescar();
                LimpiarCampos();

                txtMatricula.Enabled = true;
            }
        }

        private void BorrarVehiculo()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                try
                {
                    // Verificar si hay una fila seleccionada
                    if (dgv.CurrentRow == null)
                    {
                        MessageBox.Show("Debe seleccionar un tipo de vehículo para borrar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Obtener el ID del vehículo seleccionado
                    int.TryParse(dgv.CurrentRow.Cells[0].Value.ToString(), out int idCar);

                    // Buscar el vehículo en la base de datos
                    var carSelec = db.Vehiculos.Find(idCar);
                    if (carSelec == null)
                    {
                        MessageBox.Show("No se encontró el vehículo en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Intentar eliminar el vehículo
                    try
                    {
                        db.Vehiculos.Remove(carSelec);
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al borrar el vehículo:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void FiltrarVehiculo()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                // Verificar si el campo de filtro está vacío
                if (txtFiltrar.Text == null)
                {
                    MessageBox.Show("El campo de filtro está vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Filtrar los vehículos por matrícula
                    var filtro = txtFiltrar.Text.ToUpper();
                    // Realizar la consulta con el filtro aplicado, utilizando Contains para coincidencias parciales
                    var vehiculosFiltrados =
                        db.Vehiculos.Where(v => v.Matricula.ToUpper().Contains(filtro)).ToList();

                    dgv.DataSource = vehiculosFiltrados;
                    txtFiltrar.Enabled = false;
                }
            }
        }

        private void Refrescar()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                var vehiculos = db.Vehiculos.Include("TiposVehiculo").ToList();
                dgv.DataSource = vehiculos;

                // Ocultar la columna de la tabla,
                // utilizando el nombre de la propiedad de la tabla relacionada
                var col = dgv.Columns["TiposVehiculo"].Visible = false;
            }
        }

        private void LimpiarCampos()
        {
            txtMatricula.Text = "";
            txtMarca.Text = "";
            txtModelo.Text = "";
            cmbCategoria.SelectedIndex = -1;
            txtMatricula.Enabled = true;
            txtFiltrar.Text = "";
        }

        // Cuando se hace click en una fila del DataGridView,
        // llena los campos de texto con los datos de la fila seleccionada
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Vehiculos selec = (Vehiculos)dgv.Rows[e.RowIndex].DataBoundItem;

            txtMatricula.Text = selec.Matricula;
            txtMarca.Text = selec.Marca;
            txtModelo.Text = selec.Modelo;

            txtMatricula.Enabled = false;
        }

        // Actualiza el ComboBox con las categorías de vehículos disponibles
        private void actualizarComboBox()
        {
            using (var db = new ParkingEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                cmbCategoria.DataSource = null;
                cmbCategoria.DataSource = db.TiposVehiculo.ToList();
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "Id";
            }
        }


    }
}
