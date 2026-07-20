using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.AgregarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.AgregarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.General.Fechas;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Clientes.AgregarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Clientes.AgregarCliente
{
    public class AgregarClienteLN : IAgregarClienteLN
    {
        private readonly IAgregarClienteAD _agregarClienteAD;
        private readonly IFecha _fechas;

        public AgregarClienteLN()
        {
            _agregarClienteAD = new AgregarClienteAD();
            _fechas = new Fechas();
        }

        public int AgregarCliente(ClientesDto clienteParaAgregar) {
            clienteParaAgregar.fechaDeRegistro = _fechas.ObtenerFechaActual();
            clienteParaAgregar.estado = ObtenerElEstado();
            clienteParaAgregar.fechaDeModificacion = null;
            int cantidadDeRegistrosAfectados = _agregarClienteAD.AgregarCliente(clienteParaAgregar);
            return cantidadDeRegistrosAfectados;
        }

        private bool ObtenerElEstado()
        {
            return true;
        }
    }
}
