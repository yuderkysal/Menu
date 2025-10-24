using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Menu
{
    public partial class formularioproveedores : Form
    {
        public formularioproveedores()
        {
            InitializeComponent();
        }
        string cn = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=dblicorstore;Data Source=DESKTOP-FKSVRJ7\SQLEXPRESS";
        private void button6_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            DialogResult ds = MessageBox.Show("Desea cerrar esta ventana?", "Confirmacion", MessageBoxButtons.OKCancel);

            switch (ds)
            {
                case DialogResult.OK:
                    this.Hide();
                    menu.Show();
                    break;

                case DialogResult.Cancel:

                    break;
            }
        }

        private void formularioproveedores_Load(object sender, EventArgs e)
        {
            textBox2.Select();
            cargar();
        }
        private void cargar()
        {
            string qr = "SELECT * FROM proveedores";

            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlDataAdapter dt = new SqlDataAdapter(qr, con);
                DataTable tb = new DataTable();
                dt.Fill(tb);
                dataGridView1.DataSource = tb;
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error:{e}");
            }
            finally
            {
                con.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (Control cl in groupBox1.Controls)
            {
                if (cl is TextBox)
                {
                    ((TextBox)cl).Clear();
                    textBox6.Clear();
                    dataGridView1.Refresh();
                    cargar();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = textBox2.Text, correo = textBox3.Text, telefono = textBox4.Text;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) )
                {
                    MessageBox.Show("Debe completar todos los campos para registrar el proveedor");
                }
                else
                {
                    registrar(nombre, correo, telefono);
                }
            }
            else
            {
                MessageBox.Show("No puede registrar un proveedor con el mismo id, limpie el formularo e ingrese un nuevo proveedor");
            }
        }
        private void registrar(string nombre, string correo, string telefono)
        {
            string qr = "INSERT INTO proveedores (NombreProveedor,Telefono,CorreoElectronico) VALUES(@nombre,@telefono ,@correo)";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@nombre", nombre);
                cm.Parameters.AddWithValue("@telefono", telefono);
                cm.Parameters.AddWithValue("@correo", correo);
               
              

                int vr = cm.ExecuteNonQuery();
                if (vr > 0)
                {
                    MessageBox.Show("Datos registrados exitosamente");
                    foreach (Control cl in groupBox1.Controls)
                    {
                        if (cl is TextBox)
                        {
                            ((TextBox)cl).Clear();
                            textBox6.Clear();
                            dataGridView1.Refresh();
                            cargar();
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Error al registrar los datos");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error:{e}");
            }
            finally
            {
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int dt;
            if (int.TryParse(textBox6.Text, out dt))
            {
                dt = Convert.ToInt32(textBox6.Text);
                buscar(dt);
            }
            else
            {

                MessageBox.Show("el dato digitado no es valido");
                textBox6.Select();
            }
        }
        private void buscar(int dt)
        {

            string qr = "SELECT * FROM proveedores WHERE ProveedorID=@id";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();

                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@id", dt);
                SqlDataAdapter dp = new SqlDataAdapter(cm);
                DataTable dtb = new DataTable();
                int rw = dp.Fill(dtb);
                if (dtb.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtb;
                    dataGridView1.Refresh();

                }
                else
                {
                    MessageBox.Show("Dato no encontrado");
                    textBox6.Select();
                }

            }
            catch (Exception e)
            {
                MessageBox.Show($"Error{e}");
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nombre = textBox2.Text, correo = textBox3.Text, telefono = textBox4.Text;

            DialogResult ds = MessageBox.Show("Desea guardar este proveedor?", "Confirmacion", MessageBoxButtons.OKCancel);
            switch (ds)
            {
                case DialogResult.OK:

                    if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text)  || string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Debe selecionar un proveedor del datagriedview para actualizar los datos");
                    }
                    else
                    {
                        int id = Convert.ToInt32(textBox1.Text);
                        actualizar(nombre, correo, telefono, id);
                    }
                    break;
                case DialogResult.Cancel:

                    break;

            }
        }
        private void actualizar(string nombre, string correo, string telefono,  int id)
        {
            string qr = "UPDATE proveedores SET NombreProveedor=@nombre,Telefono=@telefono,CorreoElectronico=@correo WHERE ProveedorID=@id";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@nombre", nombre);
                cm.Parameters.AddWithValue("@telefono", telefono);
                cm.Parameters.AddWithValue("@correo", correo);
                cm.Parameters.AddWithValue("@id", id);

                int rw = cm.ExecuteNonQuery();

                if (rw > 0)
                {
                    MessageBox.Show("Datos actualizados exitosamente");
                    foreach (Control cl in groupBox1.Controls)
                    {
                        if (cl is TextBox)
                        {
                            ((TextBox)cl).Clear();
                            textBox6.Clear();
                            dataGridView1.Refresh();
                            cargar();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Error al actualizar los datos");
                }

            }
            catch (Exception e)
            {
                MessageBox.Show($"Error{e}");
            }
            finally
            {
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult ds = MessageBox.Show("Desea eliminar este proveedor?", "Confirmacion", MessageBoxButtons.OKCancel);
            switch (ds)
            {
                case DialogResult.OK:

                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Debe selecionar un proveedor del datagriedview para eliminar los datos");
                    }
                    else
                    {
                        int id = Convert.ToInt32(textBox1.Text);
                        eliminar(id);
                    }
                    break;
                case DialogResult.Cancel:

                    break;

            }
        }
        private void eliminar(int id)
        {
            string qr = "DELETE FROM proveedores WHERE ProveedorID=@id";
            SqlConnection con = new SqlConnection(cn);
            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@id", id);
                int rw = cm.ExecuteNonQuery();
                if (rw > 0)
                {
                    MessageBox.Show("Datos Eliminados Exitosamente");
                    foreach (Control cl in groupBox1.Controls)
                    {
                        if (cl is TextBox)
                        {
                            ((TextBox)cl).Clear();
                            textBox6.Clear();
                            dataGridView1.Refresh();
                            cargar();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Dato no encontrado para eliminar");
                }

            }
            catch (Exception e)
            {
                MessageBox.Show($"Error:{e}");
            }
            finally
            {
                con.Close();
            }
        }
    }
}
