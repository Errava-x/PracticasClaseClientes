using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EliminarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.General;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.EliminarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MiPrimeraSolucion.UI.Controllers
{
    public class InventarioApiController : ApiController
	{
		private readonly IObtenerElInventarioLN _obtenerElInventarioLN;
		private readonly IObtenerElRepuestoPorIdLN _obtenerElRepuestoPorId;
		private readonly IAgregarElRepuestoLN _agregarElRepuesto;
		private readonly IEditarElRepuestoLN _editarElRepuesto;
		private readonly IEliminarElRepuestoLN _eliminarElRepuesto;
		public InventarioApiController()
		{
			_obtenerElInventarioLN = new ObtenerElInventarioLN();
			_obtenerElRepuestoPorId = new ObtenerElRepuestoPorIdLN();
			_agregarElRepuesto = new AgregarElRepuestoLN();
			_editarElRepuesto = new EditarElRepuestoLN();
			_eliminarElRepuesto = new EliminarElRepuestoLN();
		}

		// GET: api/InventarioApi
		public IEnumerable<InventarioDto> Get()
        {
            return _obtenerElInventarioLN.Obtener();
        }

        // GET: api/InventarioApi/5
        public InventarioDto Get(int id)
        {
            return _obtenerElRepuestoPorId.Obtener(id);
        }

        // POST: api/InventarioApi
        public ModeloDeValidacionDto Post([FromBody]InventarioDto inventario)
        {
            ModeloDeValidacionDto laValidacion = _agregarElRepuesto.Agregar(inventario);
            return laValidacion;    
        }

        // PUT: api/InventarioApi/5
        public void Put(int id, [FromBody]InventarioDto inventario)
        {
            _editarElRepuesto.Editar(inventario);
        }

        // DELETE: api/InventarioApi/5
        public void Delete(int id)
        {   
            _eliminarElRepuesto.Eliminar(id);
        }
    }
}
