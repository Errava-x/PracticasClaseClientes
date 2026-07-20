using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.EliminarCliente;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Clientes.EliminarCliente
{
    public class EliminarClienteAD : IEliminarClienteAD
    {
        private readonly Contexto elContexto;

        public EliminarClienteAD()
        {
            elContexto = new Contexto();
        }

        public int EliminarCliente(int id)
        {
            ClienteEntidad elCliente = elContexto.Clientes.Find(id);
            if(elCliente == null)
            {
                return 0;
            }
            elContexto.Clientes.Remove(elCliente);
            return elContexto.SaveChanges();
        }
    }
}
