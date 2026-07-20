using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerElInventario
{
	public class ObtenerElInventarioAD : IObtenerElInventarioAD
	{
		private readonly Contexto elContexto;

		public ObtenerElInventarioAD()
		{
			elContexto = new Contexto();
		}

		public List<InventarioDto> ObtenerElInventario()
		{	
			List<InventarioDto> elInventarioEnBaseDeDatos = (from elRepuesto in elContexto.Inventarios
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
															 }).ToList();
			return elInventarioEnBaseDeDatos;
		}
	}
}
