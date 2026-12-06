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