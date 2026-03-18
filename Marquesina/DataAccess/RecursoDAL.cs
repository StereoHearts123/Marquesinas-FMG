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
    class RecursoDAL
    {
        public static Recurso ObtenerById(string id)
        {
            Recurso datos = null;
            try
            {              
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlMes"].ToString()))
                {
                    conn.Open();
                    string query = @"select a.ID, a.Name, a.Description, a.Code, a.DeviceCode, a.DepartmentCode, a.ResourceCode, Part.PartNumber
                            from dbo.Asset a with (nolock)
                            inner join pro.ResourceStatus rs with (nolock) on rs.Asset_ID = a.ID
                            inner join ref.SubResource sr with (nolock) on sr.Asset_ID = a.ID 
                            inner join pro.SubResourceStatus srs with (nolock) on srs.SubResource_ID = sr.ID
                            inner join ref.ItemStatus st with (nolock) on srs.ItemStatus_ID = st.ID 
                            left outer join pro.Production p with (nolock) on rs.Production_ID = p.ID 
                            left outer join ref.WorkOrder wo with (nolock) on p.WorkOrder_ID = wo.ID 
                            left outer join ref.WorkOrderPart wop with (nolock) on wop.WorkOrder_ID = wo.ID and wop.SubResourceOffset_ID = sr.SubResourceOffset_ID 
                            left outer join ref.Part Part ON Part.ID = wop.Part_ID
                            where a.IsResource = 1 and Code= @Code";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Code", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        datos = ConvertirRec(reader);
                    }
                }
                
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            Console.ReadLine();
            return datos;
        }
        private static Recurso ConvertirRec(IDataReader reader)
        {
            Recurso Datos = new Recurso();
            Datos.ID = Convert.ToInt32(reader["ID"]);
            Datos.Name = Convert.ToString(reader["Name"]);
            Datos.Description = Convert.ToString(reader["Description"]);
            Datos.Code = Convert.ToString(reader["Code"]);
            Datos.DeviceCode = Convert.ToString(reader["DeviceCode"]);
            Datos.DepartmentCode = Convert.ToString(reader["DepartmentCode"]);
            Datos.ResourceCode = Convert.ToString(reader["ResourceCode"]);
            Datos.PartNumber = Convert.ToString(reader["PartNumber"]);
            return Datos;
        }
    }
}
