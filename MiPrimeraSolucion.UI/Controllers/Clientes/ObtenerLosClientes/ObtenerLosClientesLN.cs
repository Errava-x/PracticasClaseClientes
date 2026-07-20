using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolución.LogicaDeNegocio.Clientes.ObtenerLosClientes
{
    public class ObtenerLosClientesLN: IObtenerLosClientesLN
    {
        string nombre = "ObtenerLosClientesLN";
        public ObtenerLosClientesLN()
        {
            //CONSTRUCTOR
        }

        public List<ClientesDto> Obtener()
        {
            Log("Iniciando la obtención de los clientes...");
            return new List<ClientesDto>
            {
                new ClientesDto
                {
                    id = 1,
                    identificacion = 123456789,
                    nombre = "Juan",
                    primerApellido = "Pérez",
                    segundoApellido = "Gómez",
                    telefono = "8888-1111",
                    correo = "juan.perez@gmail.com",
                    fechaDeRegistro = DateTime.Now.AddDays(-15),
                    fechaDeModificacion = DateTime.Now,
                    estado = true
                },
                new ClientesDto
                {
                    id = 2,
                    identificacion = 987654321,
                    nombre = "María",
                    primerApellido = "Rodríguez",
                    segundoApellido = "Lopez",
                    telefono = "8999-2222",
                    correo = "maria.rodriguez@gmail.com",
                    fechaDeRegistro = DateTime.Now.AddDays(-30),
                    fechaDeModificacion = DateTime.Now,
                    estado = true
                }
            };
        }



        public void Log(string mensaje)
        {
            Console.WriteLine($"[{nombre}] {mensaje}");
        }
    } 
}
