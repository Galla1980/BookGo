using BE_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BLL_327LG
{
    public class BLLSerializacion_327LG
    {
        public List<BECliente_327LG> DeserializarClientes_327LG(string ruta)
        {
            var deserializador = new XmlSerializer(typeof(List<BECliente_327LG>));
            using var fs = File.OpenRead(ruta);
            return deserializador.Deserialize(fs) as List<BECliente_327LG>
                ?? throw new OperacionRechazada("El XML no contiene una lista de clientes.", "The XML file does not contain a customer list.");
        }

        public string[] ObtenerArchivo_327LG(string ruta)
        {
            string[] lineas = File.ReadAllLines(ruta);
            return lineas;
        }

        public void SerializarClientes_327LG(List<BECliente_327LG> listaCLientes, string ruta)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Create))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<BECliente_327LG>));
                xmlSerializer.Serialize(fs, listaCLientes);
            }
        }
    }
}
