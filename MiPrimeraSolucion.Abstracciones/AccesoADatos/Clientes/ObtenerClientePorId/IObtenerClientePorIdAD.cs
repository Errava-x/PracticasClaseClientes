using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ObtenerClientePorId
{
    public interface IObtenerClientePorIdAD
    {
        ClientesDto ObtenerClientePorId(int id);
    }
}
