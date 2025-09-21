using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Confirmación : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=PABLO2007\SQLEXPRESS; Initial Catalog=Certificado; Integrated Security=True");
        public Confirmación()
        {
            InitializeComponent();
            ObtenerRegistros();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Menu v1 = new Menu();
            v1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox2.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || textBox9.Text == "" || textBox10.Text == "" || textBox11.Text == "" || textBox12.Text == "")
                {
                    MessageBox.Show("Llene los campos necesarios");
                }
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("insert into Confirmacion(folio, libro_confirmaciones, nombre, nombre_padre, nombre_madre, nombre_iglesia, fecha_confirmacion, obispo, nombre_padrino1, nombre_padrino2, observaciones) values('" + textBox2.Text + "', '" + textBox1.Text + "', '" + textBox4.Text + "','" + textBox5.Text + "', '" + textBox6.Text + "', '" + textBox7.Text + "','" + textBox8.Text + "', '" + textBox9.Text + "', '" + textBox10.Text + "','" + textBox11.Text + "', '" + textBox12.Text + "')", conn);
                    sda.SelectCommand.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Persona guardada correctamenete");
                    ObtenerRegistros();
                    limpiar();
                }
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error de Sql verificar" + ex.ToString());
            }
        }

        private void ObtenerRegistros()
        {
            SqlDataAdapter da = new SqlDataAdapter("select*from Confirmacion", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "folio");
            dataGridView1.DataSource = ds.Tables["folio"].DefaultView;
        }

        private void limpiar()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox10.Text = "";
            textBox11.Text = "";
            textBox12.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Confirmacion WHERE id_confirmacion=" + textBox13.Text;
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader;
            conn.Open();

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox13.Text = reader[0].ToString();
                    textBox2.Text = reader[1].ToString();
                    textBox1.Text = reader[2].ToString();
                    textBox4.Text = reader[3].ToString();
                    textBox5.Text = reader[4].ToString();
                    textBox6.Text = reader[5].ToString();
                    textBox7.Text = reader[6].ToString();
                    textBox8.Text = reader[7].ToString();
                    textBox9.Text = reader[8].ToString();
                    textBox10.Text = reader[9].ToString();
                    textBox11.Text = reader[10].ToString();
                    textBox12.Text = reader[11].ToString();
                }
                else
                    MessageBox.Show("Ningun regitro encontrado con el ID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            textBox13.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM Confirmacion WHERE id_confirmacion=" + textBox14.Text;

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            conn.Open();

            try
            {
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    MessageBox.Show("Registro eliminado Correctamente");
                    ObtenerRegistros();
                    textBox14.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
            finally { conn.Close(); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReporteConfirmacion rm1 = new ReporteConfirmacion();
            rm1.ShowDialog();
        }
    }
}
