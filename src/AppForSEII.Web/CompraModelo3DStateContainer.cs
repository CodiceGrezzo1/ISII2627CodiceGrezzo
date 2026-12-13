using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class CarritoItem
    {
        public Modelo3DForListDTO Modelo { get; set; } = default!;
        public int CantidadLicencias { get; set; } = 1;
        public decimal Subtotal => (decimal)Modelo.Precio * CantidadLicencias;
    }

    public class CompraModelo3DStateContainer
    {
        public List<CarritoItem> Items { get; private set; } = new();

        // DTO enlazado con el formulario (datos del cliente y método de pago)
        public CompraModelo3DForCreateDTO Compra { get; private set; } = new();

        public decimal Total => Items.Sum(i => i.Subtotal);

        public void AddModeloToCompra(Modelo3DForListDTO modelo)
        {
            var item = Items.FirstOrDefault(i => i.Modelo.Id == modelo.Id);
            if (item == null)
                Items.Add(new CarritoItem { Modelo = modelo, CantidadLicencias = 1 });
            else
                item.CantidadLicencias++;
        }

        public void RemoveItem(CarritoItem item) => Items.Remove(item);

        // 7.3: cambiar la cantidad de licencias de una línea (mínimo 1)
        public void SetCantidad(CarritoItem item, int cantidad)
        {
            item.CantidadLicencias = cantidad < 1 ? 1 : cantidad;
        }

        // 7.4: avisos de licencias que expiran en el próximo mes (o ya expiradas)
        public IEnumerable<string> AvisosLicencias
        {
            get
            {
                var ahora = DateTimeOffset.Now;
                foreach (var item in Items)
                {
                    var fecha = item.Modelo.LicenciaFechaExpiracion;
                    if (fecha == null || fecha.Value > ahora.AddMonths(1))
                        continue;

                    var licencia = item.Modelo.LicenciaNombre ?? "sin nombre";
                    if (fecha.Value < ahora)
                    {
                        yield return $"La licencia «{licencia}» de «{item.Modelo.Nombre}» ya ha expirado.";
                    }
                    else
                    {
                        var dias = (int)Math.Ceiling((fecha.Value - ahora).TotalDays);
                        yield return $"La licencia «{licencia}» de «{item.Modelo.Nombre}» expira el {fecha.Value:dd/MM/yyyy} (quedan {dias} días).";
                    }
                }
            }
        }

        // Se llama justo antes de enviar la compra a la API
        public void PrepararLineas()
        {
            Compra.LineasCompraModelo.Clear();
            foreach (var item in Items)
            {
                Compra.LineasCompraModelo.Add(new LineaCompraModeloForCreateDTO
                {
                    CantidadLicencias = item.CantidadLicencias,
                    Modelo3DId = item.Modelo.Id
                });
            }
        }

        public void ClearCart()
        {
            Items.Clear();
            Compra = new CompraModelo3DForCreateDTO();
        }
    }
}