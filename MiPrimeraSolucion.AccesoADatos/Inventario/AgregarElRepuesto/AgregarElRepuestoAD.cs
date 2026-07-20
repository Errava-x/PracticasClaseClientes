using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.AgregarElRepuesto
{
	public class AgregarElRepuestoAD : IAgregarElRepuestoAD
	{
		private readonly Contexto elContexto;

		public AgregarElRepuestoAD()
		{
			elContexto = new Contexto();
		}

		public int Agregar(InventarioDto elInventarioParaGuardar)
		{
			InventarioEntidad inventarioEntidad = ConvertirADominio(elInventarioParaGuardar);
			elContexto.Inventarios.Add(inventarioEntidad);
			int cantidadDeRegistrosAfectados = elContexto.SaveChanges();
			return cantidadDeRegistrosAfectados;
		}
		private InventarioEntidad ConvertirADominio(InventarioDto inventarioDto)
		{
			return new InventarioEntidad
			{
				anio = inventarioDto.anio,
				cantidad = inventarioDto.cantidad,
				codigoDelRepuesto = inventarioDto.codigoDelRepuesto,
				estado = inventarioDto.estado,
				fechaDeModificacion = inventarioDto.fechaDeModificacion,
				fechaDeRegistro = inventarioDto.fechaDeRegistro,
				marcaDelRepuesto = inventarioDto.marcaDelRepuesto,
				modelo = inventarioDto.modelo,
				nombreDelRepuesto = inventarioDto.nombreDelRepuesto,
				vehiculo = inventarioDto.vehiculo
			};
		}

	}
}
