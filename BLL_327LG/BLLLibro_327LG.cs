using BE_327LG;
using DAL_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLLibro_327LG(
        DALLibro_327LG dalLibro_327LG,
        EscrituraAuditada cambios)
    {
        public void CargarLibro_327LG(BELibro_327LG libro)
        {
            cambios.Ejecutar("Maestro libros", "Agregado nuevo libro", 5,
                tx => dalLibro_327LG.AgregarLibro_327LG(tx, libro), "Libro_327LG");
        }

        public void EliminarLibro_327LG(BELibro_327LG libroEliminar)
        {
            cambios.Ejecutar("Maestro libros", "Eliminado libro", 4,
                tx => dalLibro_327LG.EliminarLibro_327LG(tx, libroEliminar), "Libro_327LG");
        }

        public List<BELibro_327LG> FiltrarLibros_327LG(string? isbn, string? titulo_327LG, string? autor_327LG, string? editorial_327LG, int? edicion_327LG)
        {
            return dalLibro_327LG.BuscarLibros_327LG(isbn, titulo_327LG, autor_327LG, editorial_327LG, edicion_327LG);
        }

        public void ModificarLibro_327LG(BELibro_327LG libroModificado)
        {
            cambios.Ejecutar("Maestro libros", "Modificación libro", 5,
                tx => dalLibro_327LG.ModificarLibro_327LG(tx, libroModificado), "Libro_327LG");
        }

        public List<BELibro_327LG> ObtenerLibros_327LG()
        {
            return dalLibro_327LG.ListarLibros_327LG();
        }

        public List<BELibro_327LG> ObtenerTodosLibros_327LG()
        {
            return dalLibro_327LG.ObtenerTodosLibros_327LG();
        }
    }
}
