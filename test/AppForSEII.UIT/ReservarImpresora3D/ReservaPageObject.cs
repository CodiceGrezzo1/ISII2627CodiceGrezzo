using System;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresora3D
{
    // Utilidades comunes a las páginas de Reservar impresora 3D
    public abstract class ReservaPageObject : PageObject
    {
        protected ReservaPageObject(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Blazor repinta de forma asíncrona: espera a que la tabla tenga el número de filas esperado
        protected void WaitForRows(By table, int expectedRows)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(table).FindElement(By.TagName("tbody"))
                            .FindElements(By.TagName("tr")).Count == expectedRows;
                    }
                    catch (NoSuchElementException) { return false; }
                    catch (StaleElementReferenceException) { return false; }
                });
            }
            catch (WebDriverTimeoutException)
            {
                // si no llega al número esperado, el assert posterior informará de la diferencia
            }
        }

        // Espera a que un elemento contenga un texto
        protected bool WaitForTextContains(By by, string text)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d =>
                {
                    try { return d.FindElement(by).Text.Contains(text); }
                    catch (NoSuchElementException) { return false; }
                    catch (StaleElementReferenceException) { return false; }
                });
            }
            catch (WebDriverTimeoutException) { return false; }
        }

        // Espera a que un elemento sea visible y devuelve si lo ha sido
        protected bool IsVisibleWithin(By by)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d =>
                {
                    try { return d.FindElement(by).Displayed; }
                    catch (NoSuchElementException) { return false; }
                    catch (StaleElementReferenceException) { return false; }
                });
            }
            catch (WebDriverTimeoutException) { return false; }
        }
    }
}