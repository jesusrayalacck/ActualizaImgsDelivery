using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ActualizaImgsDelivery.Clases
{
    public class OperacionesDB
    {
        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public SqlConnection AbreConexion(string archivo, string nombreConfig)
        {
            ConfigDB configuracion = LeeXML.LeeConfigDB(archivo, nombreConfig);
            configuracion.Usr = Base64Decode(configuracion.Usr);
            configuracion.Pwd = Base64Decode(configuracion.Pwd);
            SqlConnection conexion = new SqlConnection();
            var cadenaConexion = "data source = " + configuracion.Srv + "\\" + configuracion.Instance + "; initial catalog = " + configuracion.DataBase + "; user id = " + configuracion.Usr + "; password = " + configuracion.Pwd;
            if (!string.IsNullOrWhiteSpace(cadenaConexion))
            {
                try
                {
                    conexion = new SqlConnection(cadenaConexion);
                    conexion.Open();
                }
                catch (Exception ex)
                {
                    conexion.Close();
                    MessageBox.Show("Error al conectarse a la base de datos: " + ex.Message);
                }
            }
            return conexion;
        }

        public string ejecutaSP(string nombreSP, SqlConnection conn) {
            string mensaje = string.Empty;
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(nombreSP, conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    SqlParameter outparam = cmd.Parameters.Add("@vmensaje_error",System.Data.SqlDbType.VarChar, 256);
                    outparam.Direction = System.Data.ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    mensaje = Convert.ToString(cmd.Parameters["@vmensaje_error"].Value);
                }
            }
            return mensaje;
        }

        public string insertaRegistros(IList<ImagenDelivery> registrosInserta, SqlConnection conn) {
            string resultado = string.Empty;
            List<string> operaciones = new List<string>();
            operaciones.Add("delete from UrlImagenes_DsdMerca");
            foreach (ImagenDelivery registro in registrosInserta)
            {
                operaciones.Add("insert into UrlImagenes_DsdMerca values ('"+registro.MATERIAL+"', '"+registro.URL+"')");
            }
            using (conn) 
            {
                SqlTransaction transaction = conn.BeginTransaction();
                foreach (string commandString in operaciones)
                {
                    SqlCommand cmd = new SqlCommand(commandString, conn, transaction);
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
                resultado = "OK";
            }
            return resultado;
        }

        public string ActualizaSAP_POS(SqlConnection conn) {
            string resultado = string.Empty;
            string comando = "update SAP_POS set SAP_POS.Imagen = URLS.Url FROM Delivery.dbo.UrlImagenes_DsdMerca URLS ";
            comando += "INNER JOIN Existencias777.dbo.Materiales_SAP_POS SAP_POS ON URLS.Material = SAP_POS.SAP Where LEN(TRIM(URLS.Url)) > 10";
            using (conn)
            {
                try {    
                    SqlCommand cmd = new SqlCommand(comando, conn);
                    cmd.ExecuteNonQuery();
                    resultado = "OK";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al realizar el update a la tabla  SAP_POS: " + ex.Message);
                }
            }
         
            return resultado;
        }



    }
}
