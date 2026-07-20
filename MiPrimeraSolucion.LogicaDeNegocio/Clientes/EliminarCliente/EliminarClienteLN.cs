using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.EliminarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.EliminarCliente;
using MiPrimeraSolucion.AccesoADatos.Clientes.EliminarCliente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Clientes.EliminarCliente
{
    public class EliminarClienteLN : IEliminarClienteLN
    {
        private readonly IEliminarClienteAD _eliminarClienteAD;

        public EliminarClienteLN()
        {
            _eliminarClienteAD = new EliminarClienteAD();
        }

        public int EliminarCliente(int id)
        {
            int cantidadDeRegistrosAfectados = _eliminarClienteAD.EliminarCliente(id);
            return cantidadDeRegistrosAfectados;
        }
    }
}
