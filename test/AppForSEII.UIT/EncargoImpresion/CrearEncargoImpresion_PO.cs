using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargoImpresion {
    public class CrearEncargoImpresion_PO : PageObject {

        private By _nombreClienteBy = By.Id("NombreCliente");
        private By _apellidosClienteBy = By.Id("ApellidosCliente");
        private By _direccionEnvioBy = By.Id("DireccionEnvio");
        private By _numeroTelefonoBy = By.Id("NumeroTelefono");
        private By _metodoPagoBy = By.Id("PaymentMethod");
        private By _descripcionBy = By.Id("Descripcion");

        private By _confirmarButtonBy = By.Id("Submit");
        private By _modificarPiezasButtonBy = By.Id("ModifyPiezas");

        private By _tableOfEncargoItemsBy = By.Id("TableOfEncargoItems");
        private By _totalPriceBy = By.Id("TotalPrice");
        private By _validationErrorBy = By.Id("ValidationError");
        private By _messageErrorBy = By.Id("MessageError");

        private IWebElement _nombreCliente() => _driver.FindElement(_nombreClienteBy);
        private IWebElement _apellidosCliente() => _driver.FindElement(_apellidosClienteBy);
        private IWebElement _direccionEnvio() => _driver.FindElement(_direccionEnvioBy);
        private IWebElement _numeroTelefono() => _driver.FindElement(_numeroTelefonoBy);
        private IWebElement _metodoPago() => _driver.FindElement(_metodoPagoBy);
        private IWebElement _descripcion() => _driver.FindElement(_descripcionBy);
        private IWebElement _confirmarButton() => _driver.FindElement(_confirmarButtonBy);
        private IWebElement _modificarPiezasButton() => _driver.FindElement(_modificarPiezasButtonBy);


        public CrearEncargoImpresion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FillInEncargoInfo(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string descripcion) {
            //esperamos a que el formulario esté listo para escribir
            WaitForBeingClickable(_nombreClienteBy);

            _nombreCliente().Clear();
            _nombreCliente().SendKeys(nombre);

            _apellidosCliente().Clear();
            _apellidosCliente().SendKeys(apellidos);

            _direccionEnvio().Clear();
            _direccionEnvio().SendKeys(direccion);

            _numeroTelefono().Clear();
            _numeroTelefono().SendKeys(telefono);

            _descripcion().Clear();
            _descripcion().SendKeys(descripcion);
            //pulsamos Tab para que Blazor guarde el valor del último campo escrito
            _descripcion().SendKeys(Keys.Tab);

            //seleccionamos el método de pago por el texto que se ve en el desplegable
            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByText(metodoPago);
        }

        public void ChangeCantidad(int piezaId, int cantidad) {
            By cantidadBy = By.Id($"cantidad_{piezaId}");
            WaitForBeingClickable(cantidadBy);
            IWebElement cantidadInput = _driver.FindElement(cantidadBy);
            //seleccionamos todo el contenido del campo y escribimos la nueva cantidad
            cantidadInput.SendKeys(Keys.Control + "a");
            cantidadInput.SendKeys(cantidad.ToString());
            //pulsamos Tab para que Blazor guarde la nueva cantidad
            cantidadInput.SendKeys(Keys.Tab);
        }

        public void PressConfirmarEncargo() {
            WaitForBeingClickable(_confirmarButtonBy);
            //hacemos clic con JavaScript porque el pie de página puede tapar el botón
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", _confirmarButton());
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", _confirmarButton());
        }

        public void PressModificarPiezas() {
            WaitForBeingClickable(_modificarPiezasButtonBy);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", _modificarPiezasButton());
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", _modificarPiezasButton());
        }

        public bool CheckListOfPiezasEncargo(List<string[]> expectedPiezas) {
            //comparamos las filas de la tabla (id de pieza e id de material) con las esperadas
            return CheckBodyTable(expectedPiezas, _tableOfEncargoItemsBy);
        }

        public bool CheckTotalPrice(string price) {
            //comprobamos que el precio total muestra el valor esperado
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text.Contains(price);
        }

        public bool CheckValidationErrors(List<string> expectedErrors) {
            //esperamos a que aparezca el resumen de errores de validación
            WaitForBeingVisible(_validationErrorBy);
            string actualErrors = _driver.FindElement(_validationErrorBy).Text;
            //comprobamos que aparece cada uno de los errores esperados
            foreach (var error in expectedErrors) {
                if (!actualErrors.Contains(error)) {
                    _output.WriteLine($"Error: no aparece '{error}' en: {actualErrors}");
                    return false;
                }
            }
            return true;
        }

        public bool CheckConfirmarDisabled() {
            //devolvemos true si el botón está deshabilitado
            return !(_confirmarButton().Enabled);
        }

        public string GetNombre() {
            WaitForBeingVisible(_nombreClienteBy);
            //GetAttribute("value") devuelve lo que hay escrito en el campo
            return _nombreCliente().GetAttribute("value") ?? "";
        }

        public string GetApellidos() {
            WaitForBeingVisible(_apellidosClienteBy);
            return _apellidosCliente().GetAttribute("value") ?? "";
        }

        public string GetDireccion() {
            WaitForBeingVisible(_direccionEnvioBy);
            return _direccionEnvio().GetAttribute("value") ?? "";
        }

        public string GetTelefono() {
            WaitForBeingVisible(_numeroTelefonoBy);
            return _numeroTelefono().GetAttribute("value") ?? "";
        }

        public string GetMessageError() {
            //esperamos a que aparezca el mensaje de error de la API y devolvemos su texto
            WaitForBeingVisible(_messageErrorBy);
            string actualMessage = _driver.FindElement(_messageErrorBy).Text;
            return actualMessage;
        }

    }
}