using System;
using System.Collections.Generic;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    public class CreateReserva_PO : ReservaPageObject
    {
        private readonly By _tablaResumen = By.Id("tablaResumen");

        public CreateReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private void Write(By by, string text)
        {
            var campo = _driver.FindElement(by);
            campo.Clear();
            // El Tab hace que Blazor registre el valor escrito
            campo.SendKeys(text + Keys.Tab);
        }

        // Paso 5 y 6: datos del cliente y método de pago ("Tarjeta de crédito", "PayPal" o "Bizum")
        public void FillInReservaInfo(string nombre, string apellidos, string direccion, string metodoPago)
        {
            WaitForBeingVisible(By.Id("nombre"));
            Write(By.Id("nombre"), nombre);
            Write(By.Id("apellidos"), apellidos);
            Write(By.Id("direccion"), direccion);
            new SelectElement(_driver.FindElement(By.Id("metodoPago"))).SelectByText(metodoPago);
        }

        // Flujo alternativo 7.3: cambia el tiempo de una impresora ("1 hora", "2 horas", ... "1 día", "2 días")
        public void ChangeTiempo(string nombreImpresora, string tiempo)
        {
            WaitForBeingVisible(_tablaResumen);
            var desplegable = _driver.FindElement(By.XPath(
                $"//table[@id='tablaResumen']//tr[td[1][normalize-space()='{nombreImpresora}']]//select"));
            new SelectElement(desplegable).SelectByText(tiempo);
        }

        public void PressConfirmarReserva()
        {
            WaitForBeingClickable(By.Id("confirmarReserva"));
            _driver.FindElement(By.Id("confirmarReserva")).Click();
        }

        // Flujo alternativo 7.2
        public void PressModificarImpresoras()
        {
            WaitForBeingClickable(By.Id("modificarImpresoras"));
            _driver.FindElement(By.Id("modificarImpresoras")).Click();
        }

        // Diálogo de confirmación
        public bool CheckDialogBody(string expectedBody)
        {
            return CheckModalBodyText(expectedBody, By.Id("dialogoConfirmacion"));
        }

        public void PressAceptar()
        {
            PressOkModalDialog();
        }

        // Solo se comparan las 6 primeras columnas: la fila también contiene el desplegable del tiempo
        public bool CheckResumen(List<string[]> expectedRows)
        {
            WaitForRows(_tablaResumen, expectedRows.Count);
            return CheckBodyTable(expectedRows, _tablaResumen);
        }

        public bool CheckPrecioTotal(string expectedPrice)
        {
            return WaitForTextContains(By.Id("precioTotal"), expectedPrice);
        }

        // Flujo alternativo 7.1: avisos de validación
        public bool CheckValidationError(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d => d.PageSource.Contains(expectedError));
            }
            catch (WebDriverTimeoutException) { return false; }
        }
    }
}