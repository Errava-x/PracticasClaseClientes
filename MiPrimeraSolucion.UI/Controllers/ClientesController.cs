using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.AgregarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.EliminarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ModificarCliente;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerClientePorId;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Clientes.ObtenerLosClientes;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes;
using MiPrimeraSolucion.LogicaDeNegocio.Clientes.AgregarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Clientes.EditarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Clientes.EliminarCliente;
using MiPrimeraSolucion.LogicaDeNegocio.Clientes.ObtenerClientePorId;
using MiPrimeraSolución.LogicaDeNegocio.Clientes.ObtenerLosClientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiPrimeraSolucion.UI.Controllers
{
    public class ClientesController : Controller
    {

        private readonly IObtenerLosClientesLN _obtenerLosClientesLN;
        private readonly IObtenerClientePorIdLN _obtenerClientePorIdLN;
        private readonly IAgregarClienteLN _agregarClienteLN;
        private readonly IModificarClienteLN _modificarClienteLN;
        private readonly IEliminarClienteLN _eliminarClienteLN;


        public ClientesController()
        {
            _obtenerLosClientesLN = new ObtenerLosClientesLN();
            _obtenerClientePorIdLN = new ObtenerClientePorIdLN();
            _agregarClienteLN = new AgregarClienteLN();
            _modificarClienteLN = new ModificarClienteLN();
            _eliminarClienteLN = new EliminarClienteLN();
        }

        // GET: Clientes
        public ActionResult Index()
        {
            List<ClientesDto> clientes = _obtenerLosClientesLN.ObtenerLosClientes();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int id)
        {
            ClientesDto cliente = _obtenerClientePorIdLN.ObtenerClientePorId(id);
            return View(cliente);
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        public ActionResult Create(ClientesDto clienteParaAgregar)
        {
            try
            {
                // TODO: Add insert logic here
                int cantidadDeRegistrosAfectados = _agregarClienteLN.AgregarCliente(clienteParaAgregar);
                if(cantidadDeRegistrosAfectados > 0){
                    return RedirectToAction("Index");
                }

                return View(clienteParaAgregar);
            }
            catch
            {
                return View(clienteParaAgregar);
            }
        }

        // GET: Clientes/Edit/5
        public ActionResult Edit(int id)
        {
            ClientesDto cliente = _obtenerClientePorIdLN.ObtenerClientePorId(id);
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ClientesDto clienteParaModificar)
        {
            try
            {
                // TODO: Add update logic here
                int cantidadDeRegistrosModificados = _modificarClienteLN.ModificarCliente(clienteParaModificar);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int id)
        {
            ClientesDto cliente = _obtenerClientePorIdLN.ObtenerClientePorId(id);
            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ClientesDto elClienteParaEliminar)
        {
            try
            {
                // TODO: Add delete logic here
                int cantidadDeRegistrosAfectados = _eliminarClienteLN.EliminarCliente(id);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
