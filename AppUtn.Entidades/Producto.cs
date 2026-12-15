using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public String Descripcion { get; set; }
        public String UnidaddMedida { get; set; }
        public double Precio { get; set; }
        public double Iva { get; set; }
        public int Stock { get; set; }


    }
}
