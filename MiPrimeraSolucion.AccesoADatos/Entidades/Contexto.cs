using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Entidades
{
	public class Contexto: DbContext
	{

		public Contexto() { }

		public DbSet<InventarioEntidad> Inventarios { get; set; }
        public DbSet<ClienteEntidad> Clientes { get; set; }
    }
}
