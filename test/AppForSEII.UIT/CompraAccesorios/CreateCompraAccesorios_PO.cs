using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraAccesorios
{
    public class CreateCompraAccesorios_PO : PageObject
    {
        private By _nombreCliente = By.Id("NombreCliente");
        private By _apellidosCliente = By.Id("ApellidosCliente");
        private By _direccionEnvio = By.Id("DireccionEnvio");
        private By _numeroTelefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _confirmarButton = By.Id("ConfirmarYPagar");
        private By _modificarButton = By.Id("ModificarAccesorios");
        private By _tableSelected = By.Id("TableOfSelected");
        private By _totalPrice = By.Id("TotalPrice");
        private By _errorMessage = By.Id("ErrorMessage");
        private By _stockMessage = By.Id("StockMessage");
        private By _validationSummary = By.ClassName("validation-errors");

        public CreateCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillFormularioCompra(string nombre, string apellidos, string direccion, string telefono, string metodoPago)
        {
            WaitForBeingClickable(_nombreCliente);

            var nombreEl = _driver.FindElement(_nombreCliente);
            nombreEl.Clear();
            nombreEl.SendKeys(nombre);

            var apellidosEl = _driver.FindElement(_apellidosCliente);
            apellidosEl.Clear();
            apellidosEl.SendKeys(apellidos);

            var direccionEl = _driver.FindElement(_direccionEnvio);
            direccionEl.Clear();
            direccionEl.SendKeys(direccion);

            var telefonoEl = _driver.FindElement(_numeroTelefono);
            telefonoEl.Clear();
            telefonoEl.SendKeys(telefono);
            telefonoEl.SendKeys(Keys.Tab); // asegura el onchange del último campo de texto

            var selectPago = new SelectElement(_driver.FindElement(_metodoPago));
            selectPago.SelectByValue(metodoPago);
        }

        public void PressConfirmarYPagar()
        {
            WaitForBeingClickable(_confirmarButton);
            var el = _driver.FindElement(_confirmarButton);
            // Clic por JS: otro elemento (footer fijo) tapa el botón y provoca ElementClickIntercepted
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", el);
        }

        public void PressModificarAccesorios()
        {
            WaitForBeingClickable(_modificarButton);
            var el = _driver.FindElement(_modificarButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", el);
        }

        public bool CheckSelectedAccesorios(List<string[]> expectedRows)
        {
            return CheckBodyTable(expectedRows, _tableSelected);
        }

                public void ChangeQuantity(int accesorioId, int nuevaCantidad)
        {
            By input = By.Id($"cantidadCarrito_{accesorioId}");
            WaitForBeingClickable(input);
            var el = _driver.FindElement(input);
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(nuevaCantidad.ToString());
            el.SendKeys(Keys.Tab); // dispara el @bind de Blazor
        }

        public bool CheckSubtotal(int accesorioId, string expectedSubtotal)
        {
            By subtotal = By.Id($"subtotal_{accesorioId}");
            WaitForBeingVisible(subtotal);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try { return wait.Until(d => d.FindElement(subtotal).Text.Contains(expectedSubtotal)); }
            catch (WebDriverTimeoutException) { return false; }
        }

        public bool CheckTotalPrice(string expectedTotal)
        {
            WaitForBeingVisible(_totalPrice);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try { return wait.Until(d => d.FindElement(_totalPrice).Text.Contains(expectedTotal)); }
            catch (WebDriverTimeoutException) { return false; }
        }

        public bool CheckValidationError(string expectedText)
        {
            WaitForBeingVisible(_validationSummary);
            return _driver.FindElement(_validationSummary).Text.Contains(expectedText);
        }

        public string GetNombreValue()
        {
            WaitForBeingVisible(_nombreCliente);
            return _driver.FindElement(_nombreCliente).GetAttribute("value") ?? "";
        }

        public string GetDireccionValue()
        {
            WaitForBeingVisible(_direccionEnvio);
            return _driver.FindElement(_direccionEnvio).GetAttribute("value") ?? "";
        }
    }
}