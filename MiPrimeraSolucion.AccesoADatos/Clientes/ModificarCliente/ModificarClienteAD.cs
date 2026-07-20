using MiPrimeraSolucion.Abstracciones.AccesoADatos.Clientes.ModificarCliente;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Clientes.ModificarCliente
{
    public class ModificarClienteAD : IModificarClienteAD
    {
        private readonly Contexto elContexto;
        public ModificarClienteAD() 
        { 
            elContexto = new Contexto();
        }

        public int ModificarCliente(ClientesDto clienteParaModificar)
        {
            ClienteEntidad clienteParaEditar = elContexto.Clientes.Where(ClienteEnBaseDeDatos => ClienteEnBaseDeDatos.id == clienteParaModificar.id).FirstOrDefault();
            if (clienteParaEditar != null)
            { 
                clienteParaEditar.identificacion = clienteParaModificar.identificacion;
                clienteParaEditar.nombre = clienteParaModificar.nombre;
                clienteParaEditar.primerApellido = clienteParaModificar.primerApellido;
                clienteParaEditar.segundoApellido = clienteParaModificar.segundoApellido;
                clienteParaEditar.telefono = clienteParaModificar.telefono;
                clienteParaEditar.correo = clienteParaModificar.correo;
                clienteParaEditar.fechaDeModificacion = DateTime.Now;
                clienteParaEditar.estado = clienteParaModificar.estado;
                int cantidadDeRegistrosAfectados = elContexto.SaveChanges();
                return cantidadDeRegistrosAfectados;
            }
            return 0;
        }

    }
}