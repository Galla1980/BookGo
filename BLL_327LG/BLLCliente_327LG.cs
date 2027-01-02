using BE_327LG;
using DAL_327LG;
using Services_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLCliente_327LG(
        DALCliente_327LG dalCliente_327LG,
        EscrituraAuditada cambios)
    {
        public void EliminarCliente_327LG(BECliente_327LG cliente)
        {
            cambios.Ejecutar("Préstamos y devoluciones", "Baja de cliente", 3,
                tx => dalCliente_327LG.EliminarCliente_327LG(tx, cliente), "Cliente_327LG");
        }

        public void ModificarCliente_327LG(BECliente_327LG clienteModificar)
        {
            string correoCifrado = Encriptador_327LG.EncriptarReversible_327LG(clienteModificar.Email_327LG);
            cambios.Ejecutar("Préstamos y devoluciones", "Modificación de cliente", 3,
                tx => dalCliente_327LG.ModificarCliente_327LG(tx, clienteModificar, correoCifrado), "Cliente_327LG");
        }

        public List<BECliente_327LG> ObtenerClientes_327LG()
        {
            List<BECliente_327LG> listaCLientes = dalCliente_327LG.ObtenerTodos_327LG();
            return listaCLientes;
        }

        public void RegistrarCliente_327LG(BECliente_327LG cliente)
        {
            string correoCifrado = Encriptador_327LG.EncriptarReversible_327LG(cliente.Email_327LG);
            cambios.Ejecutar("Préstamos y devoluciones", "Registro de cliente", 4,
                tx => dalCliente_327LG.CargarCliente_327LG(tx, cliente, correoCifrado), "Cliente_327LG");
        }
    }
}
