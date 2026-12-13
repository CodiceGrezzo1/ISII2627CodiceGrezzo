using System.Globalization;
using System.Text.RegularExpressions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    /// <summary>
    /// Page Object de /comprasmodelo3d/createcompra (CreateCompraModelo3D.razor):
    /// formulario de datos del cliente, método de pago, tabla de modelos seleccionados y resumen del carrito.
    /// </summary>
    public class CreateCompraModelo3D_PO : PageObject
    {
        // Formulario (ids definidos en la página Razor)
        private By _nombreCliente = By.Id("nombreCliente");
        private By _apellidosCliente = By.Id("apellidosCliente");
        private By _correo = By.Id("correo");
        private By _direccionFacturacion = By.Id("direccionFacturacion");
        private By _descripcion = By.Id("descripcion");
        private By _metodoPago = By.Id("metodoPago");
        private By _confirmarButton = By.Id("confirmar");
        private By _volverLink = By.LinkText("Volver");

        // Errores: <ValidationSummary /> pinta <ul class="validation-errors">; el error de la API es un <div class="alert alert-danger">
        private By _validationErrors = By.CssSelector("ul.validation-errors li");
        private By _apiError = By.CssSelector("div.alert.alert-danger");

        // Resumen (columna derecha)
        private By _resumenLines = By.XPath("//div[contains(@class,'col-md-4')]/p[not(strong)]");
        private By _resumenTotal = By.XPath("//div[contains(@class,'col-md-4')]/p[strong]");

        // Tabla "Modelos seleccionados" (columna izquierda, paso 5 del caso de uso)
        private By _filasSeleccionados = By.CssSelector("#TablaSeleccionados tbody tr");

        // Aviso de licencias que caducan en el próximo mes (flujo alternativo 7.4)
        private By _avisoLicencia = By.Id("avisoLicencia");

        public CreateCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private static string Normalize(string text) => Regex.Replace(text ?? "", @"\s+", " ").Trim();

        // Importe de un texto como "12,5 €" o "12.5 €" (null si no hay número)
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

        private void TypeInto(By by, string text)
        {
            var el = _driver.FindElement(by);
            el.Clear();
            if (!string.IsNullOrEmpty(text))
                el.SendKeys(text);
            el.SendKeys(Keys.Tab); // dispara el "change" para que Blazor actualice el modelo
        }

        // Clic por JS: el footer fijo puede tapar el botón y provocar ElementClickIntercepted
        private void JsClick(By by)
        {
            WaitForBeingClickable(by);
            var el = _driver.FindElement(by);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", el);
        }

        // ------------------------------------------------------------------
        // Acciones
        // ------------------------------------------------------------------

        // metodoPago es el value de la opción: "TarjetaCredito" o "Paypal"
        public void FillFormularioCompra(string nombre, string apellidos, string correo,
            string direccion, string? descripcion, string metodoPago)
        {
            WaitForBeingClickable(_nombreCliente);

            TypeInto(_nombreCliente, nombre);
            TypeInto(_apellidosCliente, apellidos);
            TypeInto(_correo, correo);
            TypeInto(_direccionFacturacion, direccion);
            if (!string.IsNullOrEmpty(descripcion))
                TypeInto(_descripcion, descripcion);

            var select = new SelectElement(_driver.FindElement(_metodoPago));
            select.SelectByValue(metodoPago);
        }

        public void PressConfirmarCompra()
        {
            JsClick(_confirmarButton);
        }

        public void PressVolver()
        {
            JsClick(_volverLink);
        }

        // ------------------------------------------------------------------
        // Comprobaciones
        // ------------------------------------------------------------------

        public string GetNombreValue()
        {
            WaitForBeingVisible(_nombreCliente);
            return _driver.FindElement(_nombreCliente).GetAttribute("value") ?? "";
        }

        public string GetCorreoValue()
        {
            WaitForBeingVisible(_correo);
            return _driver.FindElement(_correo).GetAttribute("value") ?? "";
        }

        public string GetDireccionValue()
        {
            WaitForBeingVisible(_direccionFacturacion);
            return _driver.FindElement(_direccionFacturacion).GetAttribute("value") ?? "";
        }

        // Paso 5: values de las opciones del desplegable de método de pago (en el orden en que aparecen)
        public List<string> GetMetodoPagoValues()
        {
            WaitForBeingVisible(_metodoPago);
            var select = new SelectElement(_driver.FindElement(_metodoPago));
            return select.Options.Select(o => o.GetAttribute("value") ?? "").ToList();
        }

        // Paso 6: texto del botón de confirmar (la página lo llama "Confirmar y pagar")
        public string GetConfirmarButtonText()
        {
            WaitForBeingVisible(_confirmarButton);
            return Normalize(_driver.FindElement(_confirmarButton).Text);
        }

        // true si aparece algún error (resumen de validación o mensaje de error de la API)
        public bool CheckErrorIsShown()
        {
            return WaitUntil(() =>
                _driver.FindElements(_validationErrors).Any(e => e.Displayed)
                || _driver.FindElements(_apiError).Any(e => e.Displayed), 10);
        }

        // Texto de todos los errores visibles (útil para volcarlo en el Explorador de Pruebas)
        public string GetErrorsText()
        {
            var errors = _driver.FindElements(_validationErrors).Select(e => e.Text)
                .Concat(_driver.FindElements(_apiError).Select(e => e.Text));
            return string.Join(" | ", errors);
        }

        // expectedLines: "Jarrón Decorativo Moderno x 1", ...
        public bool CheckResumenLines(params string[] expectedLines)
        {
            bool ok = WaitUntil(() =>
                _driver.FindElements(_resumenLines).Select(e => Normalize(e.Text)).SequenceEqual(expectedLines), 10);
            if (!ok)
            {
                var actual = _driver.FindElements(_resumenLines).Select(e => Normalize(e.Text));
                _output.WriteLine($"Error: \n \t expected resumen:{string.Join(" | ", expectedLines)} \n \t actual resumen:{string.Join(" | ", actual)}");
            }
            return ok;
        }

        public bool CheckResumenTotal(decimal expectedTotal)
        {
            return WaitUntil(() =>
            {
                var m = Regex.Match(_driver.FindElement(_resumenTotal).Text, @"\d+(?:[.,]\d+)?");
                return m.Success
                    && decimal.Parse(m.Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture) == expectedTotal;
            }, 10);
        }

        // Paso 5: la tabla "Modelos seleccionados" tiene una fila con estas columnas:
        // Nombre | Categoría | Licencia | Formato | Licencias | Precio | Subtotal
        public bool CheckModeloSeleccionado(string nombre, string categoria, string licencia, string formato,
            int cantidad, decimal precio, decimal subtotal)
        {
            bool ok = WaitUntil(() =>
                _driver.FindElements(_filasSeleccionados).Any(r =>
                {
                    var c = r.FindElements(By.TagName("td")).Select(t => Normalize(t.Text)).ToList();
                    return c.Count == 7
                        && c[0] == nombre
                        && c[1] == categoria
                        && c[2] == licencia
                        && c[3] == formato
                        && c[4] == cantidad.ToString()
                        && Amount(c[5]) == precio
                        && Amount(c[6]) == subtotal;
                }), 10);

            if (!ok)
            {
                var actual = _driver.FindElements(_filasSeleccionados).Select(r => Normalize(r.Text));
                _output.WriteLine($"Error: \n \t expected fila:{nombre} | {categoria} | {licencia} | {formato} | {cantidad} | {precio} | {subtotal} \n \t actual filas:{string.Join(" // ", actual)}");
            }
            return ok;
        }

        // Flujo 7.4: el formulario también avisa de la licencia que caduca pronto
        public bool CheckAvisoLicencia(string licencia, string modelo)
        {
            bool ok = WaitUntil(() =>
            {
                var aviso = _driver.FindElement(_avisoLicencia);
                string texto = Normalize(aviso.Text);
                return aviso.Displayed && texto.Contains(licencia) && texto.Contains(modelo) && texto.Contains("expir");
            }, 10);

            if (!ok)
            {
                var textos = _driver.FindElements(_avisoLicencia).Select(e => Normalize(e.Text));
                _output.WriteLine($"Error: \n \t se esperaba un aviso de la licencia '{licencia}' del modelo '{modelo}' \n \t avisos mostrados:{string.Join(" | ", textos)}");
            }
            return ok;
        }
    }
}