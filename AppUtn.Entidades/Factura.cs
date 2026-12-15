using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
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
        public int Proveedor { get; set; }

        public int ProveedorId { get; set; } //FK
        public int ClienteId { get; set; } //FK
        public Cliente Cliente { get; set; } // Navigation property
        public Proveedor Provedor { get; set; } // Navigation property
        
    }
}
