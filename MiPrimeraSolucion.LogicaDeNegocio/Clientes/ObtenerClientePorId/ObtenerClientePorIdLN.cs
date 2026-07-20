using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ObtenerClientePorId;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerClientePorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Clientes.ObtenerClientePorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Clientes.ObtenerClientePorId
{
    public class ObtenerClientePorIdLN : IObtenerClientePorIdLN
    {
        private readonly IObtenerClientePorIdAD _obtenerClientePorIdAD;

        public ObtenerClientePorIdLN()
        {
            _obtenerClientePorIdAD = new ObtenerClientePorIdAD();
        }

        public ClientesDto ObtenerClientePorId(int id)
        {
            return _obtenerClientePorIdAD.ObtenerClientePorId(id);

        }
}
}
