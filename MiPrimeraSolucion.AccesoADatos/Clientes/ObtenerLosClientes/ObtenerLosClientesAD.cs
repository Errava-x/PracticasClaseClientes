using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoADatos.Clientes.ObtenerLosClientes
{
    public class ObtenerLosClientesAD : IObtenerLosClientesAD
    {
        private readonly Contexto elContexto;

        public ObtenerLosClientesAD()
        {
            elContexto = new Contexto();
        }

        public List<ClientesDto> ObtenerLosClientes()
        {
            List<ClientesDto> losClientesEnBaseDeDatos = (from elCliente in elContexto.Clientes
                                                          select new ClientesDto
                                                          {
                                                              id = elCliente.id,
                                                              identificacion = elCliente.identificacion,
                                                              nombre = elCliente.nombre,
                                                              primerApellido = elCliente.primerApellido,
                                                              segundoApellido = elCliente.segundoApellido,
                                                              telefono = elCliente.telefono,
                                                              correo = elCliente.correo,
                                                              fechaDeRegistro = elCliente.fechaDeRegistro,
                                                              fechaDeModificacion = (DateTime)elCliente.fechaDeModificacion,
                                                              estado = elCliente.estado
                                                          }).ToList();
            Console.WriteLine("se hizo una iteracion");
            return losClientesEnBaseDeDatos;
        }
    }
}
