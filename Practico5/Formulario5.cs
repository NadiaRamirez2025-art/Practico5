using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practico5
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();

            
            }
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text.Length > 0)
            {
                string texto = txtNombre.Text;
                txtNombre.Text = char.ToUpper(texto[0]) + texto.Substring(1).ToLower();
                txtNombre.SelectionStart = txtNombre.Text.Length; // mantiene el cursor al final
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (txtApellido.Text.Length > 0)
            {
                string texto = txtApellido.Text;
                txtApellido.Text = char.ToUpper(texto[0]) + texto.Substring(1).ToLower();
                txtApellido.SelectionStart = txtApellido.Text.Length; // mantiene el cursor al final
            }
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp|Todos los archivos|*.*";
                ofd.Title = "Seleccione una imagen";

                if (ofd.ShowDialog() == DialogResult.OK)
                {

                    picUser.Image = Image.FromFile(ofd.FileName);

                    txtFoto.Text = ofd.FileName;


                }
            }
        }


        public static string StrSacaValoresString(string rutaPathFichero)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaPathFichero))
                {
                    MessageBox.Show("Debe seleccionar un archivo");
                    return "";
                }

                string chrsOut = "";
                string chrsIn = rutaPathFichero;

                if (chrsIn.Contains("\\"))
                {
                    for (int idx = chrsIn.Length - 1; idx >= 0; idx--)
                    {
                        if (chrsIn[idx] == '\\')
                        {
                            chrsOut = chrsIn.Substring(idx + 1);
                            break;
                        }
                    }
                }
                else if (chrsIn.Length > 2 && chrsIn[1] == ':')
                {
                    // Caso tipo "C:archivo.txt"
                    chrsOut = chrsIn.Substring(2);
                }
                else
                {
                    chrsOut = chrsIn;
                }

                return chrsOut;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\nProcedimiento: StrSacaValoresString", "AVISO DE ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return "";
            }
        }


        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApellido.Text) ||
       string.IsNullOrWhiteSpace(txtNombre.Text) ||
       string.IsNullOrWhiteSpace(txtSaldo.Text) ||
       string.IsNullOrWhiteSpace(txtFoto.Text) ||
       (!rbHombre.Checked && !rbMujer.Checked))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int rowIndex = dgvDatos.Rows.Add(
                txtApellido.Text,
                txtNombre.Text,
                dtpFechaNac.Value.ToShortTimeString(),
                rbHombre.Checked ? "Hombre" : "Mujer",
                "Eliminar",
                txtSaldo.Text,
                picUser.Image,
                txtFoto.Text
            );
            

            DataGridViewRow fila = dgvDatos.Rows[rowIndex];
            // Resaltar fila si el saldo es menor a 50
            if (float.Parse(txtSaldo.Text) < 50)
            {

                fila.Cells[5].Style.BackColor = Color.Red;
            }

            txtApellido.Clear();
            txtNombre.Clear();
            txtSaldo.Clear();
            txtFoto.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
            picUser.Image = null;
            dtpFechaNac.Value = DateTime.Now;

        }

       
        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDatos.Columns[e.ColumnIndex].Name == "btnEliminar" && e.RowIndex >= 0)
            {
                DialogResult result = MessageBox.Show("¿Desea eliminar este registro?",
                                                      "Confirmar",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    dgvDatos.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void form1_load(object sender, EventArgs e)
        {
            // Agregar columna de botón solo si no existe
            if (dgvDatos.Columns["btnEliminar"] == null)
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "btnEliminar";
                colEliminar.HeaderText = "Acción";
                colEliminar.Text = "Eliminar";
                colEliminar.UseColumnTextForButtonValue = true; // muestra "Eliminar" en todas las filas
                dgvDatos.Columns.Add(colEliminar);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txtSaldo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}


