using Microsoft.EntityFrameworkCore;

public class AppUtnApiContext(DbContextOptions<AppUtnApiContext> options) : DbContext(options)
{
    public DbSet<AppUtn.Api.Models.Cliente> Clientes { get; set; } = default!;
    public DbSet<AppUtn.Api.Models.Proveedor> Proveedores { get; set;} = default!;
    public DbSet<AppUtn.Api.Models.Factura> Facturas { get; set; } = default!;
    public DbSet<AppUtn.Api.Models.FacturaDetalle> FacturaDetalles { get; set; } = default!;
    public DbSet<AppUtn.Api.Models.Producto> Productos { get; set; } = default!;

}
