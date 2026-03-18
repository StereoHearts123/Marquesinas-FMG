using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Marquesina
{
    class ConexionBD
    {
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataReader dr;

        /*-------------------------------*/
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection Conexion = new SqlConnection(@"Data source=10.217.1.41; Initial Catalog=Prueba_Reloj; User Id=app; Password='Mrea$ql123';");
            Conexion.Open();
            return Conexion;
        }
        /*-----------------------------------*/
        public ConexionBD()
        {
            try
            {
                cnn = new SqlConnection("Data source=10.217.1.41; Initial Catalog=Prueba_Reloj; User Id=app; Password='Mrea$ql123';");
                cnn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La conexión a la BD no ha sido exitosa:", ex.ToString());
            }
        }
        public void LlenarRecurso(ComboBox cr)
        {
            try
            {
                cmd = new SqlCommand("SELECT id_recurso, MARS_CATALOG_ID_LH, MARS_CATALOG_ID_RH FROM recursos ", cnn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cr.Items.Add(dr["id_recurso"].ToString());
                }
                cr.SelectedIndex = 0;
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se lleno el ComboBox:" + ex.ToString());
            }
        }
    }
}
