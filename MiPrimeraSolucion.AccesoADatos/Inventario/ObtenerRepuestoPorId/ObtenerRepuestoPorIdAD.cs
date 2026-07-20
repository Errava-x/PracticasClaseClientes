using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerRepuestoPorId
{
	public class ObtenerRepuestoPorIdAD : IObtenerRepuestoPorIdAD
	{
		private readonly Contexto elContexto;

		public ObtenerRepuestoPorIdAD()
		{
			elContexto = new Contexto();
		}

		public InventarioDto Obtener(int id)
		{
			InventarioDto elRepuestoBuscado = (from elRepuesto in elContexto.Inventarios
											   where elRepuesto.id == id
											   select new InventarioDto
											   {
												   id = elRepuesto.id,
												   anio = elRepuesto.anio,
												   codigoDelRepuesto = elRepuesto.codigoDelRepuesto,
												   marcaDelRepuesto = elRepuesto.marcaDelRepuesto,
												   modelo = elRepuesto.modelo,
												   nombreDelRepuesto = elRepuesto.nombreDelRepuesto,
												   vehiculo = elRepuesto.vehiculo,
												   estado = elRepuesto.estado,
												   fechaDeModificacion = elRepuesto.fechaDeModificacion,
												   fechaDeRegistro = elRepuesto.fechaDeRegistro,
												   cantidad = elRepuesto.cantidad
											   }).FirstOrDefault();
			return elRepuestoBuscado;
		}
	}
}
