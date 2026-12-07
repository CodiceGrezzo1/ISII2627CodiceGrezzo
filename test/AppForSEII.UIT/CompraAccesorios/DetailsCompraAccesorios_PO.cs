using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraAccesorios
{
    public class DetailsCompraAccesorios_PO : PageObject
    {
        private By _compraId = By.Id("CompraId");
        private By _fechaCompra = By.Id("FechaCompra");
        private By _nombreCliente = By.Id("NombreCliente");
        private By _apellidosCliente = By.Id("ApellidosCliente");
        private By _direccionEnvio = By.Id("DireccionEnvio");
        private By _numeroTelefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _tableComprados = By.Id("TableOfAccesoriosComprados");
        private By _backToList = By.Id("BackToList");

        public DetailsCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckCompraDetails(string nombre, string apellidos, string direccion, string telefono, string metodoPago, string total)
        {
            WaitForBeingVisible(_compraId);

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            return wait.Until(d =>
            {
                try
                {
                    bool idOk = int.TryParse(d.FindElement(_compraId).Text, out int id) && id > 0;
                    bool fechaOk = !string.IsNullOrWhiteSpace(d.FindElement(_fechaCompra).Text);
                    bool nombreOk = d.FindElement(_nombreCliente).Text.Contains(nombre);
                    bool apellidosOk = d.FindElement(_apellidosCliente).Text.Contains(apellidos);
                    bool direccionOk = d.FindElement(_direccionEnvio).Text.Contains(direccion);
                    bool telefonoOk = d.FindElement(_numeroTelefono).Text.Contains(telefono);
                    bool pagoOk = d.FindElement(_metodoPago).Text.Contains(metodoPago);
                    bool totalOk = d.FindElement(_precioTotal).Text.Contains(total);

                    return idOk && fechaOk && nombreOk && apellidosOk && direccionOk && telefonoOk && pagoOk && totalOk;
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

        public bool CheckPurchasedAccesorios(List<string[]> expectedLineas)
        {
            WaitForBeingVisible(_tableComprados);
            return CheckBodyTable(expectedLineas, _tableComprados);
        }

        public void ClickBackToList()
        {
            WaitForBeingClickable(_backToList);
            _driver.FindElement(_backToList).Click();
        }
    }
}