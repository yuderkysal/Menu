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
    public partial class formularioproductos : Form
    {
        public formularioproductos()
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

        private void formularioproductos_Load(object sender, EventArgs e)
        {
            textBox2.Select();
            cargar();
            combo();
        }

        private void combo() {
            string qr = "SELECT CategoriaID,NombreCategoria FROM categorias";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr,con);
                SqlDataReader rd = cm.ExecuteReader();
                DataTable tb = new DataTable();
                tb.Load(rd);

                comboBox1.DataSource = tb;
                comboBox1.DisplayMember = "NombreCategoria";
                comboBox1.ValueMember = "CategoriaID";

                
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


        private void cargar()
        {
            string qr = "SELECT * FROM productos";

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
                    combo();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox5.Text)||comboBox1.SelectedValue==null)
                {
                    MessageBox.Show("Debe completar todos los campos para registrar el producto");
                }
                else
                {
                    string nombre = textBox2.Text, descripcion = textBox5.Text;
                    decimal precio = Convert.ToDecimal(textBox3.Text);
                    int stock = Convert.ToInt32(textBox4.Text),categoria=Convert.ToInt32(comboBox1.SelectedValue);
                     registrar(nombre,precio,stock,descripcion,categoria);
                }
            }
            else
            {
                MessageBox.Show("No puede registrar un producto con el mismo id, limpie el formularo e ingrese un nuevo producto");
            }
        }
        private void registrar(string nombre, decimal precio,int stock,string descripcion,int categoria)
        {
            string qr = "INSERT INTO productos (NombreProducto,Descripcion,Precio,Stock,CategoriaID) VALUES(@nombre,@descripcion,@precio,@stock,@categoria)";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@nombre", nombre);
                cm.Parameters.AddWithValue("@descripcion",descripcion );
                cm.Parameters.AddWithValue("@precio", precio);
                cm.Parameters.AddWithValue("@stock", stock);
                cm.Parameters.AddWithValue("@categoria", categoria);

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
                            combo();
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

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; 
            }

          
            if (e.KeyChar == '.' && textBox1.Text.Contains("."))
            {
                e.Handled = true; 
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }


            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nombre = textBox2.Text, descripcion=textBox5.Text;

            DialogResult ds = MessageBox.Show("Desea actualizar este producto?", "Confirmacion", MessageBoxButtons.OKCancel);
            switch (ds)
            {
                case DialogResult.OK:

                    if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox1.Text)||comboBox1.SelectedValue==null)
                    {
                        MessageBox.Show("Debe selecionar un producto del datagriedview para actualizar los datos");
                    }
                    else
                    {
                        int id = Convert.ToInt32(textBox1.Text),stock=Convert.ToInt32(textBox4.Text),categoria=(int)comboBox1.SelectedValue;
                        decimal precio = Convert.ToDecimal(textBox3.Text); 
                        actualizar(id,nombre,descripcion,precio,stock,categoria);
                    }
                    break;
                case DialogResult.Cancel:

                    break;

            }
        }

        private void actualizar(int id,string nombre,string descripcion,decimal precio, int stock,int categoria)
        {
            string qr = "UPDATE productos SET NombreProducto=@nombre,Descripcion=@descripcion,Precio=@precio,Stock=@stock,CategoriaID=@categoria WHERE ProductoID=@id";
            SqlConnection con = new SqlConnection(cn);

            try
            {
                con.Open();
                SqlCommand cm = new SqlCommand(qr, con);
                cm.Parameters.AddWithValue("@nombre", nombre);
                cm.Parameters.AddWithValue("@descripcion",descripcion );
                cm.Parameters.AddWithValue("@precio", precio);
                cm.Parameters.AddWithValue("@stock", stock);
                cm.Parameters.AddWithValue("@categoria",categoria);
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
                            combo();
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

            string qr = "SELECT * FROM productos WHERE ProductoID=@id";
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
                textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                var cat = dataGridView1.Rows[e.RowIndex].Cells["CategoriaID"].Value;
                comboBox1.SelectedValue = cat;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult ds = MessageBox.Show("Desea eliminar este producto?", "Confirmacion", MessageBoxButtons.OKCancel);
            switch (ds)
            {
                case DialogResult.OK:

                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Debe selecionar un producto del datagriedview para eliminar los datos");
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
            string qr = "DELETE FROM productos WHERE ProductoID=@id";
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
                            combo();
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
