using System.Globalization;
using System.Text.RegularExpressions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelo3D
{
    /// <summary>
    /// Page Object de /comprasmodelo3d/createcompra (CreateCompraModelo3D.razor):
    /// formulario de datos del cliente, método de pago y resumen del carrito.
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

        public CreateCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private static string Normalize(string text) => Regex.Replace(text ?? "", @"\s+", " ").Trim();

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

        // metodoPago es el value de la opción: "TarjetaCredito", "Paypal" o "Bizum"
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
    }
}

 