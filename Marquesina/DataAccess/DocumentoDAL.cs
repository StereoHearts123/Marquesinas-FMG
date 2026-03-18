using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Marquesina.DataAccess.Entidades;

namespace Marquesina.DataAccess
{
    class DocumentoDAL
    {
        public static Documento ObtenerDocumento(string recurso, string statement, string catid)
        {
            Documento doc = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConn"].ToString()))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("SP_ObtenerDocumento", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Estacion", SqlDbType.NVarChar).Value = recurso;
                    cmd.Parameters.Add("@Statement", SqlDbType.NVarChar).Value = statement;
                    cmd.Parameters.Add("@Catid", SqlDbType.NVarChar).Value = catid;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            doc = new Documento();
                            doc.Direccion = reader["Direccion"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return doc;
        }
        private static Documento ConvertirDoc(IDataReader reader)
        {
            Documento doc = new Documento();
            doc.Direccion  = Convert.ToString(reader["Direccion"]);
            return doc;
        }
        public static Documento ObtenerDocumentoSR(string Recurso, string Num_Parte, string Statement)
        {
            Documento doc = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConn"].ToString()))
                {
                    conn.Open();
                    string query = @"SP_Linea";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Recurso", SqlDbType.NVarChar).Value = Recurso;
                    cmd.Parameters.Add("@PartNumber", SqlDbType.NVarChar).Value = Num_Parte;
                    cmd.Parameters.Add("@Statement", SqlDbType.NVarChar).Value = Statement;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        doc = ConvertirDoc(reader);
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return doc;
        }
        //OBTENER LISTADO DE ALERTAS 
        public static List<Documento> DocumentosAlertas(string Recurso, string Statement, string Side)
        {
            List<Documento> lista = new List<Documento>();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConn"].ToString()))
                {
                    conn.Open();
                    string query = @"SP_ObtenerMarquesina";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Recurso", SqlDbType.NVarChar).Value = Recurso;
                    cmd.Parameters.Add("@Statement", SqlDbType.NVarChar).Value = Statement;
                    cmd.Parameters.Add("@Side", SqlDbType.NVarChar).Value = Side;
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(ConvertirDoc(reader));
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return lista;
        }
    }
}
