using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ObtenerClientePorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Clientes.ObtenerClientePorId
{
    public class ObtenerClientePorIdAD : IObtenerClientePorIdAD
    {
        private readonly Contexto elContexto;

        public ObtenerClientePorIdAD()
        {
            elContexto = new Contexto();
        }

        public ClientesDto ObtenerClientePorId(int id)
        {
            ClientesDto elClienteBuscado = (from elCliente in elContexto.Clientes
                                            where elCliente.id == id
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
                                            }).FirstOrDefault();
            return elClienteBuscado;
        }
}
}
