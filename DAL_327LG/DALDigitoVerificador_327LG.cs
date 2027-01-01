using BE_327LG;
using Services_327LG;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALDigitoVerificador_327LG : DALAbstracta_327LG, IDALDigitoVerificador_327LG
    {


        private static string Consulta(string tabla)
        {
            if (tabla is not ("Cliente_327LG" or "Libro_327LG" or "Ejemplar_327LG" or
                "Prestamo_327LG" or "Sancion_327LG" or "Factura_327LG" or "Distribuidor_327LG" or
                "SolicitudCotizacion_327LG" or "SolicitudLibro_327LG" or "OrdenCompra_327LG" or
                "OrdenCompraDetalle_327LG" or "Recepcion_327LG" or "RecepcionDetalle_327LG"))
                throw new InvalidOperationException("Tabla fuera del alcance de la demo.");
            return $"SELECT * FROM dbo.[{tabla}]";
        }

        public BEDigitoVerificador_327LG Calcular(ITransaccion_327LG tx, string tabla)
        {
            // Acumular ambos controles sobre las mismas filas, sin copiar la tabla en memoria.
            using var cmd = tx.Comando(Consulta(tabla));
            using var filas = cmd.ExecuteReader();
            var columnas = new BigInteger[filas.FieldCount];
            BigInteger horizontal = 0;
            bool hayFilas = false;
            while (filas.Read())
            {
                hayFilas = true;
                BigInteger sumaFila = 0;
                for (int i = 0; i < columnas.Length; i++)
                {
                    var valor = Valor(filas.GetValue(i).ToString() ?? string.Empty);
                    sumaFila += valor;
                    columnas[i] += valor;
                }
                horizontal += Valor(sumaFila.ToString());
            }

            BigInteger vertical = 0;
            if (hayFilas)
                foreach (var suma in columnas)
                    vertical += Valor(suma.ToString());

            return new BEDigitoVerificador_327LG(tabla, horizontal.ToString("X"), vertical.ToString("X"));
        }

        private static BigInteger Valor(string texto) =>
            BigInteger.Parse("00" + Encriptador_327LG.HashIntegridad(texto), NumberStyles.HexNumber);

        public void GuardarDigitoVerificador_327LG(ITransaccion_327LG tx, BEDigitoVerificador_327LG dv)
        {
            using var cmd = tx.Comando("""
                UPDATE DigitoVerificador_327LG
                SET DigitoHorizontal_327LG = @horizontal, DigitoVertical_327LG = @vertical
                WHERE NombreTabla_327LG = @nombre
                """);
            cmd.Parameters.AddWithValue("@horizontal", dv.DigitoVerificadorHorizontal_327LG);
            cmd.Parameters.AddWithValue("@vertical", dv.DigitoVerificadorVertical_327LG);
            cmd.Parameters.AddWithValue("@nombre", dv.NombreTabla_327LG);
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException($"Falta el control de integridad de {dv.NombreTabla_327LG}.");
        }

        public List<BEDigitoVerificador_327LG> ObtenerTodos_327LG(ITransaccion_327LG tx)
        {
            using var cmd = tx.Comando("""
                SELECT NombreTabla_327LG, DigitoHorizontal_327LG, DigitoVertical_327LG
                FROM DigitoVerificador_327LG
                """);
            using var reader = cmd.ExecuteReader();
            var lista = new List<BEDigitoVerificador_327LG>();
            while (reader.Read())
                lista.Add(new BEDigitoVerificador_327LG(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
            return lista;
        }
    }
}
