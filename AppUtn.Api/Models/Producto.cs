using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace AppUtn.Api.Models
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
        public String Clasificacion { get; set; }
    }
}
