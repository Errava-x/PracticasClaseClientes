using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.AgregarElRepuesto
{
	public interface IAgregarElRepuestoLN
	{
		ModeloValidacionAgregarInventarioDto Agregar(InventarioDto elInventarioParaGuardar);
	}
}
