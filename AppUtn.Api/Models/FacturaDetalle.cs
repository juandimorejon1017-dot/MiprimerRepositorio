namespace AppUtn.Api.Models
{
    public class FacturaDetalle
    {
        public int Id { get; set; } //PK
        public int Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }

        public int FacturaId { get; set; }
        public int ProductoId { get; set; }

        public Factura? Factura { get; set; }
        public Producto? Producto { get; set; }

    }
}
