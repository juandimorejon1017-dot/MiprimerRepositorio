using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class FacturaDetalle
    {
        public int Id { get; set; } //PK
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
        public int FacturaId { get; set; }
        public int ProductoId { get; set; }
        public Factura Factura { get; set; }
        public Producto Producto { get; set; }

    }
}
