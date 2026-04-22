using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace ActualizaImgsDelivery.Clases
{
    public class LeeXML
    {
		
		internal static ConfigDB LeeConfigDB(string archivo, string nombreConfig)
		{
			ConfigDB configDB = new ConfigDB();
			XmlDocument doc = new XmlDocument();

			if (!File.Exists(archivo))
			{
				MessageBox.Show("No se encontró el archivo de configuración de base de datos, favor de verificar.");
				return configDB;
			}
			doc.Load(archivo);


			foreach (XmlNode node in doc.DocumentElement.ChildNodes)
			{
				if ((node.Name == "BASE_DE_DATOS") && (node.Attributes.GetNamedItem("Nombre").Value == nombreConfig))
				{
					if (node.HasChildNodes)
					{
						for (int i = 0; i < node.ChildNodes.Count; i++)
						{
							switch (node.ChildNodes[i].Name)
							{
								case "INSTANCIA":
									configDB.Instance = node.ChildNodes[i].InnerText;
									break;
								case "BASE":
									configDB.DataBase = node.ChildNodes[i].InnerText;
									break;
								case "PUERTO":
									configDB.Port = node.ChildNodes[i].InnerText;
									break;
								case "SERVIDOR":
									configDB.Srv = node.ChildNodes[i].InnerText;
									break;
								case "USUARIO":
									configDB.Usr = node.ChildNodes[i].InnerText;
									break;
								case "PASSWORD":
									configDB.Pwd = node.ChildNodes[i].InnerText;
									break;
							}
						}
					}
				}

				

			}
			return configDB;
		}

	}
}
