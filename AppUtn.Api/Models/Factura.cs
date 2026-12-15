using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AppUtn.Entidades;

namespace AppUtn.Api.Models
{
    public class Factura
    {
        [Key]
        public int Id { get; set; } //PK
        public String NumeroFactura { get; set; }
        public String Autorizacion { get; set; }
        public String ClaveACceso { get; set; }
        public DateTime FechaEmision { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }

        public int ProveedorId { get; set; } //FK
        public int ClienteId { get; set; } //FK
        public Cliente? Cliente { get; set; } // Navigation property
        public Proveedor? Proveedor { get; set; } // Navigation property
    }
}
