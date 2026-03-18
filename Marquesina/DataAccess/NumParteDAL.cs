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
    class NumParteDAL
    {
        public static NumParte ObtenerPartNumer(string Recurso, string Side, int ID_subresource)
        {
            NumParte numero = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlMes"].ToString()))
                {
                    conn.Open();
                    string query = @"Select TOP 1 ROW_NUMBER() over (partition by SUBRESOURCE_ID order by [timestamp] desc) as RN, SUBRESOURCE_ID, CURRENT_CATID, PREVIOUS_CATID
	                FROM [MES].[MES].[TBL_PRO_CHGOVR] where SUBRESOURCE_ID = @ID_subresource";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID_subresource", ID_subresource);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        numero = ConvertirNumero(reader);
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return numero;
        }
        private static NumParte ConvertirNumero(IDataReader reader)
        {
            NumParte num = new NumParte();
            num.PartNumber = Convert.ToString(reader["CURRENT_CATID"]);
            return num;
        }



    }
}
