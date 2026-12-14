using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    public class ListImpresorasParaReservar_PO : ReservaPageObject
    {
        private readonly By _filtroNombre = By.Id("filtroNombre");
        private readonly By _filtroTipo = By.Id("filtroTipo");
        private readonly By _buscar = By.Id("buscar");
        private readonly By _verCarrito = By.Id("verCarrito");
        private readonly By _reservarImpresoras = By.Id("reservarImpresoras");
        private readonly By _tablaImpresoras = By.Id("tablaImpresoras");
        private readonly By _tablaCarrito = By.Id("tablaCarrito");
        private readonly By _carritoVacio = By.Id("mensajeCarritoVacio");

        public ListImpresorasParaReservar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Paso 1: el cliente selecciona "Reservar impresora 3D" en el menú
        public void OpenFromMenu()
        {
            // Blazor puede repintar el menú entre buscar el enlace y pulsarlo: se reintenta
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(d =>
            {
                var link = d.FindElement(By.Id("ReservarImpresora"));
                if (!link.Displayed || !link.Enabled) return false;
                link.Click();
                return true;
            });
            WaitForBeingVisible(_filtroNombre);
        }

        // Abre una dirección directamente (para probar la precondición y los accesos directos)
        public void OpenDirectly(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }

        // Flujo alternativo 2.2: filtrar por nombre y tipo ("Todos", "Filamento", "Resina" o "Polímero")
        public void FilterImpresoras(string nombre, string tipo)
        {
            WaitForBeingVisible(_filtroNombre);
            var campoNombre = _driver.FindElement(_filtroNombre);
            campoNombre.Clear();
            // El Tab hace que Blazor registre el valor escrito
            campoNombre.SendKeys(nombre + Keys.Tab);
            new SelectElement(_driver.FindElement(_filtroTipo)).SelectByText(tipo);
            _driver.FindElement(_buscar).Click();
        }

        // Paso 3: añade una impresora al carrito, identificada por su nombre
        public void AddImpresora(string nombre)
        {
            WaitForBeingVisible(_tablaImpresoras);
            _driver.FindElement(By.XPath(
                $"//table[@id='tablaImpresoras']//tr[td[1][normalize-space()='{nombre}']]//button")).Click();
        }

        public void AddImpresoras(List<string> nombres)
        {
            foreach (var nombre in nombres)
                AddImpresora(nombre);
        }

        private bool CartIsOpen() =>
            _driver.FindElements(_tablaCarrito).Any() || _driver.FindElements(_carritoVacio).Any();

        // Muestra el detalle del carrito si está oculto
        public void ShowCart()
        {
            if (!CartIsOpen())
                _driver.FindElement(_verCarrito).Click();
        }

        public void RemoveImpresoraFromCart(string nombre)
        {
            ShowCart();
            WaitForBeingVisible(_tablaCarrito);
            _driver.FindElement(By.XPath(
                $"//table[@id='tablaCarrito']//tr[td[1][normalize-space()='{nombre}']]//button")).Click();
        }

        public void PressReservarImpresoras()
        {
            WaitForBeingClickable(_reservarImpresoras);
            _driver.FindElement(_reservarImpresoras).Click();
        }

        public bool CheckListOfImpresoras(List<string[]> expectedRows)
        {
            WaitForRows(_tablaImpresoras, expectedRows.Count);
            return CheckBodyTable(expectedRows, _tablaImpresoras);
        }

        // Flujo alternativo 2.1
        public bool CheckNoImpresorasMessage(string expectedMessage)
        {
            return WaitForTextContains(By.Id("mensajeSinImpresoras"), expectedMessage);
        }

        // Texto del botón del carrito, por ejemplo "Carrito (2) - 25.50 €"
        public bool CheckCartSummary(string expectedText)
        {
            return WaitForTextContains(_verCarrito, expectedText);
        }

        // Contenido del carrito: nombre, modelo, tipo, tiempo y subtotal
        public bool CheckCartTable(List<string[]> expectedRows)
        {
            ShowCart();
            WaitForRows(_tablaCarrito, expectedRows.Count);
            return CheckBodyTable(expectedRows, _tablaCarrito);
        }

        // Flujo alternativo 5: el botón "Reservar impresoras" se desactiva con el carrito vacío
        public bool CheckReservarImpresorasDisabled()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d => !d.FindElement(_reservarImpresoras).Enabled);
            }
            catch (WebDriverTimeoutException) { return false; }
        }

        // Precondición: sin sesión se redirige al login
        public bool CheckRedirectedToLogin()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d => d.Url.Contains("Account/Login"));
            }
            catch (WebDriverTimeoutException) { return false; }
        }
    }
}