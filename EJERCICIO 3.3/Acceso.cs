using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_3._3
{
    internal class Acceso
    {

        public HashSet<string> UsuariosRegistrados { get; private set; }
        public HashSet<string> UsuariosEnEvento { get; private set; }

        public Acceso()
        {
            UsuariosRegistrados = new HashSet<string>();
            UsuariosEnEvento = new HashSet<string>();
        }

        public bool AgregarRegistrado(string nombre)
        {

            return UsuariosRegistrados.Add(nombre.Trim());
        }

        public bool AgregarAsistente(string nombre)
        {
            return UsuariosEnEvento.Add(nombre.Trim());
        }

        public int ObtenerTotalAsistentes()
        {
            return UsuariosEnEvento.Count;
        }

        public List<string> ObtenerNoRegistradosQueAsistieron()
        {
            return UsuariosEnEvento
                .Except(UsuariosRegistrados)
                .ToList();
        }

        public List<string> ObtenerRegistradosQueNoAsistieron()
        {
            return UsuariosRegistrados
                .Except(UsuariosEnEvento)
                .ToList();
        }
    }
}
