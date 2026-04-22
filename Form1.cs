using ActualizaImgsDelivery.Clases;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace ActualizaImgsDelivery
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool encuentraElemento(int material, IList<ImagenDelivery> registrosImagenes) {
            bool resultado = false;

            if (material == 32341) {
                int i = 0;
            }

            var materiales =
            from imagenDelivery in registrosImagenes
            where imagenDelivery.MATERIAL.Equals(material)  
            select new
            {
                material = imagenDelivery.MATERIAL
            };

            resultado = materiales.Count() > 0;

            return resultado;

        }

        private void procesoboton1()
        {

            if (System.IO.File.Exists("proc_manual.txt")) {
                return;
            }
            
            WebRequest request = WebRequest.Create(textBox1.Text);
            request.Credentials = CredentialCache.DefaultCredentials;

            WebResponse response = request.GetResponse();

            string responseFromServer = string.Empty;
            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                responseFromServer = reader.ReadToEnd();

            }

            response.Close();

            JArray jsonDescargado = JArray.Parse(responseFromServer);
            IList<JToken> registros = jsonDescargado.Children().ToList();

            IList<ImagenDelivery> registrosImagenes = new List<ImagenDelivery>();

            foreach (JToken registro in registros)
            {
                try
                {
                    ImagenDelivery imagenDelivery = JsonConvert.DeserializeObject<ImagenDelivery>(registro.ToString());

                    if (!string.IsNullOrEmpty(imagenDelivery.URL) && !encuentraElemento(imagenDelivery.MATERIAL, registrosImagenes))
                    {
                        registrosImagenes.Add(imagenDelivery);
                    }
                    else
                    {
                        new EscribirLog("El registro para el material " + imagenDelivery.MATERIAL + " no se procesará debido a que no contiene URL.", false);
                    }
                }
                catch (Exception ex)
                {
                    new EscribirLog("No fué posible serializar el siguiente registro: " + registro.ToString(), false);
                    new EscribirLog("Debido al siguiente error: " + ex.Message, false);
                }

            }

            foreach (ImagenDelivery imagen in registrosImagenes)
            {
                richTextBox1.AppendText(imagen.MATERIAL + " - " + imagen.URL + "\r\n");

            }

            if (registrosImagenes.Count > 0)
            {
                OperacionesDB operacionesDB = new OperacionesDB();
                SqlConnection connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                richTextBox1.Text = "Resultado de respaldar información: " + operacionesDB.ejecutaSP("spRespaldaImgDsdMerca", connection);
                connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                string resultadoProceso = operacionesDB.insertaRegistros(registrosImagenes, connection);
                if (resultadoProceso != "OK")
                {
                    new EscribirLog("Error restaurando e insertando datos: "+resultadoProceso, false);
                    connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                    richTextBox1.Text = "ERROR AL PROCESAR: \n " + resultadoProceso + "\n RESULTADO RESTAURACIÓN: \n" + operacionesDB.ejecutaSP("spRestauraImgDsdMerca", connection);
                }
                else
                {
                    richTextBox1.AppendText("\n RESULTADO DEL PROCESAMIENTO: \n" + resultadoProceso);
                    connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                    resultadoProceso = operacionesDB.ActualizaSAP_POS(connection);
                    if (resultadoProceso != "OK")
                    {
                        new EscribirLog("Error al actualizar tabla sap_pos: " + resultadoProceso, false);
                        connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                        richTextBox1.Text = "\n ERROR AL PROCESAR: \n " + resultadoProceso + "\n RESULTADO RESTAURACIÓN: \n" + operacionesDB.ejecutaSP("spRestauraImgDsdMerca", connection);
                    }
                    else
                    {
                        richTextBox1.AppendText("\n RESULTADO DEL PROCESAMIENTO tabla sap_pos: \n" + resultadoProceso);
                        new EscribirLog("PROCESO FINALIZADO OK", false);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay elementos para realizar la actualización");
            }

            Application.Exit();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            WebRequest request = WebRequest.Create(textBox1.Text);
            request.Credentials = CredentialCache.DefaultCredentials;

            WebResponse response = request.GetResponse();
            
            string responseFromServer = string.Empty;
            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                responseFromServer = reader.ReadToEnd();
                
            }

            response.Close();

            JArray jsonDescargado = JArray.Parse(responseFromServer);
            IList<JToken> registros = jsonDescargado.Children().ToList();

            IList<ImagenDelivery> registrosImagenes = new List<ImagenDelivery>();

            foreach (JToken registro in registros) {
                try
                {
                    ImagenDelivery imagenDelivery = JsonConvert.DeserializeObject<ImagenDelivery>(registro.ToString());

                    if (!string.IsNullOrEmpty(imagenDelivery.URL) && !encuentraElemento(imagenDelivery.MATERIAL, registrosImagenes))
                    {
                        registrosImagenes.Add(imagenDelivery);
                    }
                    else
                    {
                        new EscribirLog("El registro para el material " + imagenDelivery.MATERIAL + " no se procesará debido a que no contiene URL.", false);
                    }
                }
                catch (Exception ex) {
                    new EscribirLog("No fué posible serializar el siguiente registro: "+ registro.ToString(), false);
                    new EscribirLog("Debido al siguiente error: "+ex.Message, false);
                }
                
            }

            foreach (ImagenDelivery imagen in registrosImagenes)
            {
                richTextBox1.AppendText(imagen.MATERIAL + " - " + imagen.URL + "\r\n");

            }

            if (registrosImagenes.Count > 0)
            {
                OperacionesDB operacionesDB = new OperacionesDB();
                SqlConnection connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                richTextBox1.Text = "Resultado de respaldar información: " + operacionesDB.ejecutaSP("spRespaldaImgDsdMerca", connection);
                connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                string resultadoProceso = operacionesDB.insertaRegistros(registrosImagenes, connection);
                if (resultadoProceso != "OK")
                {
                    connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                    richTextBox1.Text = "ERROR AL PROCESAR: \n " + resultadoProceso + "\n RESULTADO RESTAURACIÓN: \n" + operacionesDB.ejecutaSP("spRestauraImgDsdMerca", connection);
                }
                else
                {
                    richTextBox1.AppendText("\n RESULTADO DEL PROCESAMIENTO: \n" + resultadoProceso);
                    connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                    resultadoProceso = operacionesDB.ActualizaSAP_POS(connection);
                    if (resultadoProceso != "OK")
                    {
                        connection = operacionesDB.AbreConexion("config.xml", "Delivery");
                        richTextBox1.Text = "\n ERROR AL PROCESAR: \n " + resultadoProceso + "\n RESULTADO RESTAURACIÓN: \n" + operacionesDB.ejecutaSP("spRestauraImgDsdMerca", connection);
                    }
                    else
                    {
                        richTextBox1.AppendText("\n RESULTADO DEL PROCESAMIENTO tabla sap_pos: \n" + resultadoProceso);
                    }
                }
            }
            else 
            {
                MessageBox.Show("No hay elementos para realizar la actualización");
            } 

            /*
             * 
             * las actualizaciones sí y sólo sí el json trae registros
             * y que el registo traiga URL
             * 
             * generar una bitácora para excepciones
             * 
             * 
             * actualización automática configurable en día y hora
             * actualización bajo demanda sin validación de día y hora

             aquí ingresar a tabla urlimagenes_dsdmerca

             actualizar tabla materiales_sap_pos el campo imagen con el campo de la url

            Servidor: DBCCKDEV
            IP: 10.6.5.8
            User: AdminDEV
            Pass: 4dm1NQ4cck21


             */

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
         //   ConfigDB configDB = LeeXML.LeeConfigDB("C:\\cck\\IMGS DELIVERY\\config.xml", "Delivery");
            OperacionesDB operacionesDB = new OperacionesDB();
            SqlConnection connection = operacionesDB.AbreConexion("C:\\cck\\IMGS DELIVERY\\config.xml", "Delivery");
            richTextBox1.Text = operacionesDB.ejecutaSP("spRespaldaImgDsdMerca", connection);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OperacionesDB operacionesDB = new OperacionesDB();
            SqlConnection connection = operacionesDB.AbreConexion("C:\\cck\\IMGS DELIVERY\\config.xml", "Delivery");
            richTextBox1.Text = operacionesDB.ejecutaSP("spRestauraImgDsdMerca", connection);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //después de leer todo el desmadre de configuración se arma una cadena
            string cadenaArmada = "^(?=.*\\d)(?=.*[\\u0021-\\u002b\\u003c-\\u0040])(?=.*[A-Z])(?=.*[a-z])\\S{8,16}$";
            //esa cadena se le puede pasar a donde la vas a usar sin pex
            Regex rgx = new Regex(@cadenaArmada);
            MessageBox.Show(rgx.IsMatch(textBox1.Text).ToString());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            procesoboton1();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("url_procesa.txt"))
            {
                int i = 0;
                foreach (string linea in System.IO.File.ReadAllLines("url_procesa.txt")) {
                    if (i == 0 && !linea.Equals(string.Empty)) {
                        textBox1.Text = linea;
                    }
                    i++;
                }
            }
            procesoboton1();
        }
    }
}
