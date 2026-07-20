using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.AgregarCliente;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Clientes.AgregarCliente
{
    public class AgregarClienteAD : IAgregarClienteAD
    {
        private readonly Contexto elContexto;

        public AgregarClienteAD()
        {
            elContexto = new Contexto();
        }

        public int AgregarCliente(ClientesDto clienteParaAgregar)
        {
            ClienteEntidad clienteEntidad = ConvertirADominio(clienteParaAgregar);
            elContexto.Clientes.Add(clienteEntidad);
            int cantidadDeRegistrosAfectados = elContexto.SaveChanges();
            return cantidadDeRegistrosAfectados;
        }

        private ClienteEntidad ConvertirADominio (ClientesDto clienteDto)
        {
            return new ClienteEntidad
            {
                identificacion = clienteDto.identificacion,
                nombre = clienteDto.nombre,
                primerApellido = clienteDto.primerApellido,
                segundoApellido = clienteDto.segundoApellido,
                correo = clienteDto.correo,
                telefono = clienteDto.telefono,
                fechaDeModificacion = clienteDto.fechaDeModificacion,
                fechaDeRegistro = clienteDto.fechaDeRegistro,                
                estado = clienteDto.estado
            };
        }
    }
}
