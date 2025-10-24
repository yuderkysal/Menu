using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Menu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
          
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_MouseEnter(object sender, EventArgs e)
        {
            label6.Cursor = Cursors.Hand;
            label6.ForeColor = Color.LightBlue;
        }

        private void label6_MouseLeave(object sender, EventArgs e)
        {
            label6.Cursor = Cursors.Default;
            label6.ForeColor = Color.Black;
        }

        private void label2_MouseEnter(object sender, EventArgs e)
        {
            label2.Cursor = Cursors.Hand;
            label2.ForeColor = Color.LightBlue;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.Cursor = Cursors.Default;
            label2.ForeColor = Color.White;
        }

        private void label3_MouseEnter(object sender, EventArgs e)
        {
            label3.Cursor = Cursors.Hand;
            label3.ForeColor = Color.LightBlue;
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {
            label3.Cursor = Cursors.Default;
            label3.ForeColor = Color.White;
        }

        private void label4_MouseEnter(object sender, EventArgs e)
        {
            label4.Cursor = Cursors.Hand;
            label4.ForeColor = Color.LightBlue;
        }

        private void label4_MouseLeave(object sender, EventArgs e)
        {
            label4.Cursor = Cursors.Default;
            label4.ForeColor = Color.White;
        }

        private void label5_MouseEnter(object sender, EventArgs e)
        {
            label5.Cursor = Cursors.Hand;
            label5.ForeColor = Color.LightBlue;
        }

        private void label5_MouseLeave(object sender, EventArgs e)
        {
            label5.Cursor = Cursors.Default;
            label5.ForeColor = Color.White;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            formularioclientes cl = new formularioclientes();
            this.Hide();
            cl.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            formulariocategoria ct = new formulariocategoria();
            this.Hide();
            ct.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            formularioproveedores pr = new formularioproveedores();
            this.Hide();
            pr.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            formularioproductos pro = new formularioproductos();
            this.Hide();
            pro.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
