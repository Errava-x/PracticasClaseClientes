using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerLosClientes
{
    public interface IObtenerLosClientesLN
    {
        List<ClientesDto> ObtenerLosClientes();
    }
}
