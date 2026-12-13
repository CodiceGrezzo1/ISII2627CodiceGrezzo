using System.Globalization;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    // Page Object de /comprasmodelo3d/detailcompra (DetailCompraModelo3D.razor).
    // La página pinta cada dato como un <p> con un <strong>Etiqueta:</strong> y el valor, sin ids,
    // así que cada fila se localiza por el texto de su etiqueta.
    public class DetailsCompraModelo3D_PO : PageObject
    {
        private const string _lblNumero = "Número de compra:";
        private const string _lblFecha = "Fecha:";
        private const string _lblCliente = "Cliente:";
        private const string _lblCorreo = "Correo electrónico:";
        private const string _lblDireccion = "Dirección de facturación:";
        private const string _lblMetodoPago = "Método de pago:";

        public DetailsCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private By Row(string label) =>
            By.XPath($"//p[strong[normalize-space()='{label}']]");

        // Devuelve solo el valor de la fila (sin la etiqueta)
        private string ValueOf(IWebDriver d, string label) =>
            d.FindElement(Row(label)).Text.Replace(label, "").Trim();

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
    }
}
