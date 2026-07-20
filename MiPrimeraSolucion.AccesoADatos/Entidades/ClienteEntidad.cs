using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Entidades
{
    [Table("CLIENTES")]
    public class ClienteEntidad
    {

        [Column("ID")]
        [Key]
        public int id { get; set; }
        [Column("IDENTIFICACION")]
        public int identificacion { get; set; }
        [Column("NOMBRE")]
        public string nombre { get; set; }
        [Column("PRIMER_APELLIDO")]
        public string primerApellido { get; set; }
        [Column("SEGUNDO_APELLIDO")]
        public string segundoApellido { get; set; }
        [Column("TELEFONO")]
        public string telefono { get; set; }
        [Column("CORREO")]
        public string correo { get; set; }
        [Column("FECHA_REGISTRO")]
        public DateTime fechaDeRegistro { get; set; }
        [Column("FECHA_MODIFICACION")]
        public DateTime? fechaDeModificacion { get; set; }
        [Column("ESTADO")]
        public bool estado { get; set; }
    }
}
