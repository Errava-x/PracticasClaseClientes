using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.AgregarCliente
{
    public interface IAgregarClienteAD
    {
        int AgregarCliente(ClientesDto clienteParaAgregar);
    }
}
