using System.ComponentModel.DataAnnotations;

namespace AppUtn.Api.Models
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; } //PK
        public String RazonSocial { get; set; }
        public String Email { get; set; }

        public String Telefono { get; set; }

        public String Direccion { get; set; }

        public String CedulaRuc { get; set; }
    }
}
