using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EliminarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.EliminarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace MiPrimeraSolucion.UI.Controllers
{
    public class InventarioController : Controller
    {
        private readonly IObtenerElInventarioLN _obtenerElInventarioLN;
        private readonly IObtenerElRepuestoPorIdLN _obtenerElRepuestoPorId;
        private readonly IAgregarElRepuestoLN _agregarElRepuesto;
        private readonly IEditarElRepuestoLN _editarElRepuesto;
        private readonly IEliminarElRepuestoLN _eliminarElRepuesto;
        private string hola = "hola";
        private int valorHola = 0;
		public InventarioController()
        {
            _obtenerElInventarioLN = new ObtenerElInventarioLN();
			_obtenerElRepuestoPorId = new ObtenerElRepuestoPorIdLN();
			_agregarElRepuesto = new AgregarElRepuestoLN();
			_editarElRepuesto = new EditarElRepuestoLN();
			_eliminarElRepuesto = new EliminarElRepuestoLN();
		}

        [Authorize(Roles ="Administrador")]

		// GET: Inventario
		public ActionResult Index()
        {
            List<InventarioDto> inventarios = _obtenerElInventarioLN.Obtener();
			return View(inventarios);
        }

		public JsonResult ObtenerElInventario()
		{
			List<InventarioDto> inventarios = _obtenerElInventarioLN.Obtener();
			return Json(inventarios, JsonRequestBehavior.AllowGet);
		}

        public ActionResult ObtenerMiVistaParcial(int id)
        {
            List<InventarioDto> inventarios = _obtenerElInventarioLN.Obtener();
			//if(!modeloDeValidacion.esValido)
			//{
			//return Json(inventarios, JsonRequestBehavior.AllowGet); 

			//}
			return PartialView("_ObtenerInventarioVistaParcial", inventarios);
		}


		// GET: Inventario/Details/5
		public ActionResult Details(int id)
        {
            InventarioDto inventario = _obtenerElRepuestoPorId.Obtener(id);
			return View(inventario);
        }

        // GET: Inventario/Create
        public ActionResult AgregarRepuesto()
        {
            return View();
        }

        // POST: Inventario/Create
        [HttpPost]
        public ActionResult AgregarRepuesto(InventarioDto elInventarioParaGuardar)
        {
            try
            {
                // TODO: Add insert logic here
			    ModeloValidacionAgregarInventarioDto modeloDeValidacion = _agregarElRepuesto.Agregar(elInventarioParaGuardar);
                if (modeloDeValidacion.esValido && modeloDeValidacion.cantidadDeDatosAgregados > 0){
					return RedirectToAction("Index");
				}
            ViewBag.MensajeDeValidacion = modeloDeValidacion.mensajeDeValidacion;
				return View(elInventarioParaGuardar);
			}
            catch
            {
                return View(elInventarioParaGuardar);
            }
        }

        // GET: Inventario/Edit/5
        public ActionResult Edit(int id)
        {
			InventarioDto inventario = _obtenerElRepuestoPorId.Obtener(id);
			return View(inventario);
		}

        // POST: Inventario/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, InventarioDto elInventarioParaEditar)
        {
            try
            {
                // TODO: Add update logic here
                int cantidadDeDatosModificados = _editarElRepuesto.Editar(elInventarioParaEditar);
				return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Inventario/Delete/5
        public ActionResult Delete(int id)
        {
			InventarioDto inventario = _obtenerElRepuestoPorId.Obtener(id);
			return View(inventario);
		}

        // POST: Inventario/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, InventarioDto elInventarioParaEliminar)
        {
            try
            {
                // TODO: Add delete logic here
                int cantidadDeDatosModificados = _eliminarElRepuesto.Eliminar(id);
				return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
