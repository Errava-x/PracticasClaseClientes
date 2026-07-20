using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ModificarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ModificarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.General.Fechas;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Clientes.ModificarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Clientes.EditarCliente
{
    public class ModificarClienteLN : IModificarClienteLN
    {

        private readonly IModificarClienteAD _modificarClienteAD;
        private readonly IFecha _fechas;

        public ModificarClienteLN()
        {
            _modificarClienteAD = new ModificarClienteAD();
            _fechas = new Fechas();
        }

        public int ModificarCliente(ClientesDto clienteParaModificar)
        {            
            int cantidadDeRegistrosAfectados = _modificarClienteAD.ModificarCliente(clienteParaModificar);
            return cantidadDeRegistrosAfectados;
        }

    }
}
