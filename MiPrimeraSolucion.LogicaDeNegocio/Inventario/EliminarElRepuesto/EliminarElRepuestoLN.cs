using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EliminarElRepuesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.EliminarElRepuesto
{
	public class EliminarElRepuestoLN : IEliminarElRepuestoLN
	{
		public EliminarElRepuestoLN()
		{

		}

		public int Eliminar(int id)
		{
			DateTime fechaEliminacion = DateTime.Now;
			return 0;
		}
	}
}
