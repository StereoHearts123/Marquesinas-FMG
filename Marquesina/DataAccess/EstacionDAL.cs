using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using Marquesina.DataAccess.Entidades;

namespace Marquesina.DataAccess
{
    class EstacionDAL
    {
        public static List<Estacion> ObtenerEstaciones()
        {
            List<Estacion> lista = new List<Estacion>();
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlMes"].ToString()))
                {
                    con.Open();
                    string query = @"SELECT R.ID, R.RESOURCENAME, R.DEPT, R.RESOURCE, R.PATH, S. ID AS SUBRESOURCE
                                    FROM [MES].[MES].[TBL_RESOURCE] AS R
                                    INNER JOIN [MES].[MES].[TBL_SUBRESOURCE] S ON R.ID = S.RESOURCE_ID AND S.ACTIVE = 1 AND S.CATID_PATH_NUMBER=1
                                    WHERE R.ACTIVE ='1' ORDER BY RESOURCENAME";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Estacion pEstacion = new Estacion();
                        pEstacion.RESOURCENAME = reader.GetString(3);
                        pEstacion.SUBRESOURCE = reader.GetInt32(5);
                        lista.Add(pEstacion);
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return lista;
        }
        /*public static List<Estacion> ObtenerLineas(string recurso)
        {
            List<Estacion> lista = new List<Estacion>();
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConnect"].ToString()))
                {
                    con.Open();
                    string query = @"select estacion, num_parte from Estacion where recurso=@recurso ";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@recurso", recurso);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Estacion pLinea = new Estacion();
                        pLinea.estacion = reader.GetString(0);
                        pLinea.num_parte = reader.GetString(1);
                        lista.Add(pLinea);
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return lista;
        }*/
    }
}
