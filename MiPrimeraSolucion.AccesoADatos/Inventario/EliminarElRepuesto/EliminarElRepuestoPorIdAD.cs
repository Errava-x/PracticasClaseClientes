using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.EliminarElRepuesto;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.EliminarElRepuesto
{
	public class EliminarElRepuestoPorIdAD : IEliminarElRepuestoPorIdAD
	{
		private readonly Contexto elContexto;

		public EliminarElRepuestoPorIdAD()
		{
			elContexto = new Contexto();
		}

		public int EliminarElRepuestoPorId(int id)
		{
			InventarioEntidad elRepuesto = elContexto.Inventarios.Find(id);
			if (elRepuesto == null)
			{
				return 0;
			}
			elContexto.Inventarios.Remove(elRepuesto);
			return elContexto.SaveChanges();
		}
	}
}
