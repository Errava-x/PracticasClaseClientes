using AccesoADatos.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerElInventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolución.LogicaDeNegocio.Clientes.ObtenerLosClientes
{
    public class ObtenerLosClientesLN : IObtenerLosClientesLN
    {
        private readonly IObtenerLosClientesAD _obtenerLosClientesAD;
        string nombre = "ObtenerLosClientesLN";
        public ObtenerLosClientesLN()
        {
            _obtenerLosClientesAD = new ObtenerLosClientesAD();
        }

        public List<ClientesDto> ObtenerLosClientes()
        {
            Log("Iniciando la obtención de los clientes...");

            List<ClientesDto> clientes = _obtenerLosClientesAD.ObtenerLosClientes();
            return clientes;
        }

        public void Log(string mensaje)
        {
            Console.WriteLine($"[{nombre}] {mensaje}");
        }
    }
}
