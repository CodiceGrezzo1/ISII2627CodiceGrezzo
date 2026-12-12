using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargoImpresion {
    public class DetalleEncargoImpresion_PO : PageObject {

        private By _nameSurnameBy = By.Id("NameSurname");
        private By _deliveryAddressBy = By.Id("DeliveryAddress");
        private By _phoneNumberBy = By.Id("PhoneNumber");
        private By _paymentMethodBy = By.Id("PaymentMethod");
        private By _orderDateBy = By.Id("OrderDate");
        private By _descriptionBy = By.Id("Description");

        private By _tableOfPiezasBy = By.Id("OrderedPiezas");
        private By _totalPriceBy = By.Id("TotalPrice");
        private By _errorMessageBy = By.Id("ErrorMessage");


        public DetalleEncargoImpresion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public bool CheckEncargoDetail(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string descripcion) {
            //esperamos a que se cargue la página de detalle tras crear el encargo
            WaitForBeingVisible(_nameSurnameBy);

            bool result = true;

            //comprobamos cada uno de los datos mostrados en la página
            result = result && _driver.FindElement(_nameSurnameBy).Text.Contains($"{nombre} {apellidos}");
            result = result && _driver.FindElement(_deliveryAddressBy).Text.Contains(direccion);
            result = result && _driver.FindElement(_phoneNumberBy).Text.Contains(telefono);
            result = result && _driver.FindElement(_paymentMethodBy).Text.Contains(metodoPago);
            //la fecha del encargo debe ser la de hoy
            result = result && _driver.FindElement(_orderDateBy).Text.Contains(DateTime.Now.ToString("dd/MM/yyyy"));
            //la descripción solo aparece si se ha escrito alguna
            if (descripcion != "")
                result = result && _driver.FindElement(_descriptionBy).Text.Contains(descripcion);

            if (!result) _output.WriteLine("Error: los datos del encargo no coinciden con los esperados");
            return result;
        }

        public bool CheckListOfPiezasEncargadas(List<string[]> expectedPiezas) {
            //comparamos las filas de la tabla de piezas encargadas con las esperadas
            return CheckBodyTable(expectedPiezas, _tableOfPiezasBy);
        }

        public bool CheckTotalPrice(string price) {
            //comprobamos que el precio total muestra el valor esperado
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text.Contains(price);
        }

        public string GetErrorMessage() {
            //esperamos a que aparezca el mensaje de error y devolvemos su texto
            WaitForBeingVisible(_errorMessageBy);
            string actualMessage = _driver.FindElement(_errorMessageBy).Text;
            return actualMessage;
        }

    }
}