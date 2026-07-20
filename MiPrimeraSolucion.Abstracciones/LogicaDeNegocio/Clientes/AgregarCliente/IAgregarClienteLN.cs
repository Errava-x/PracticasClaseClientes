using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.AgregarCliente
{
    public interface IAgregarClienteLN
    {
        int AgregarCliente(ClientesDto clienteParaAgregar);
    }
}
