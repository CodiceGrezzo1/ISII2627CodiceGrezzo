using System.Globalization;
using System.Text.RegularExpressions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    // Page Object de /comprasmodelo3d/detailcompra (DetailCompraModelo3D.razor).
    // La cabecera se pinta como <p><strong>Etiqueta:</strong> valor</p> (sin ids), así que cada fila
    // se localiza por su etiqueta. Los modelos comprados están en la tabla #TablaModelosComprados.
    public class DetailsCompraModelo3D_PO : PageObject
    {
        private const string _lblNumero = "Número de compra:";
        private const string _lblFecha = "Fecha:";
        private const string _lblCliente = "Cliente:";
        private const string _lblCorreo = "Correo electrónico:";
        private const string _lblDireccion = "Dirección de facturación:";
        private const string _lblMetodoPago = "Método de pago:";
        private const string _lblDescripcion = "Descripción:";
        private const string _lblPrecioTotal = "Precio total:";

        private By _filasModelos = By.CssSelector("#TablaModelosComprados tbody tr");

        public DetailsCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private By Row(string label) =>
            By.XPath($"//p[strong[normalize-space()='{label}']]");

        // Devuelve solo el valor de la fila (sin la etiqueta)
        private string ValueOf(IWebDriver d, string label) =>
            d.FindElement(Row(label)).Text.Replace(label, "").Trim();

        private static string Normalize(string text) => Regex.Replace(text ?? "", @"\s+", " ").Trim();

        // Importe de un texto como "12,50 €" o "12.50 €" (null si no hay número)
        private static decimal? Amount(string text)
        {
            var m = Regex.Match(text ?? "", @"\d+(?:[.,]\d+)?");
            if (!m.Success) return null;
            return decimal.Parse(m.Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        private bool WaitUntil(Func<bool> condition, int seconds)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(seconds));
                wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                wait.Until(d => condition());
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool CheckCompraDetails(string nombre, string apellidos, string correo,
            string direccion, string metodoPago)
        {
            // La página muestra "Cargando..." hasta que la API responde
            WaitForBeingVisible(Row(_lblNumero));

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                return wait.Until(d =>
                {
                    try
                    {
                        bool idOk = int.TryParse(ValueOf(d, _lblNumero), out int id) && id > 0;

                        // La compra se acaba de crear: su fecha debe ser "ahora" (margen de 5 minutos)
                        bool fechaOk = DateTime.TryParseExact(ValueOf(d, _lblFecha), "dd/MM/yyyy HH:mm",
                                           CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)
                                       && Math.Abs((DateTime.Now - fecha).TotalMinutes) < 5;

                        string cliente = ValueOf(d, _lblCliente);
                        bool clienteOk = cliente.Contains(nombre) && cliente.Contains(apellidos);

                        bool correoOk = ValueOf(d, _lblCorreo).Contains(correo);
                        bool direccionOk = ValueOf(d, _lblDireccion).Contains(direccion);
                        bool pagoOk = ValueOf(d, _lblMetodoPago).Contains(metodoPago);

                        return idOk && fechaOk && clienteOk && correoOk && direccionOk && pagoOk;
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine("Error: los datos de la página de detalle no coinciden con los esperados.");
                return false;
            }
        }

        // Paso 7: la tabla de modelos comprados tiene exactamente estas filas, en este orden:
        // Nombre | Categoría | Formato | Licencias | Precio | Subtotal
        public bool CheckModelosComprados(
            List<(string nombre, string categoria, string formato, int cantidad, decimal precio, decimal subtotal)> esperados)
        {
            bool ok = WaitUntil(() =>
            {
                var filas = _driver.FindElements(_filasModelos).ToList();
                if (filas.Count != esperados.Count) return false;

                for (int i = 0; i < filas.Count; i++)
                {
                    var c = filas[i].FindElements(By.TagName("td")).Select(t => Normalize(t.Text)).ToList();
                    var e = esperados[i];
                    if (c.Count != 6
                        || c[0] != e.nombre
                        || c[1] != e.categoria
                        || c[2] != e.formato
                        || c[3] != e.cantidad.ToString()
                        || Amount(c[4]) != e.precio
                        || Amount(c[5]) != e.subtotal)
                        return false;
                }
                return true;
            }, 10);

            if (!ok)
            {
                var actual = _driver.FindElements(_filasModelos).Select(r => Normalize(r.Text));
                var expected = esperados.Select(e =>
                    $"{e.nombre} {e.categoria} {e.formato} {e.cantidad} {e.precio} {e.subtotal}");
                _output.WriteLine($"Error: \n \t expected filas:{string.Join(" // ", expected)} \n \t actual filas:{string.Join(" // ", actual)}");
            }
            return ok;
        }

        // Paso 7: descripción de la compra y precio total
        public bool CheckDescripcionYPrecioTotal(string descripcion, decimal precioTotal)
        {
            bool ok = WaitUntil(() =>
                ValueOf(_driver, _lblDescripcion) == descripcion
                && Amount(ValueOf(_driver, _lblPrecioTotal)) == precioTotal, 10);

            if (!ok)
            {
                _output.WriteLine($"Error: \n \t expected descripción:'{descripcion}' total:{precioTotal}");
            }
            return ok;
        }
    }
}