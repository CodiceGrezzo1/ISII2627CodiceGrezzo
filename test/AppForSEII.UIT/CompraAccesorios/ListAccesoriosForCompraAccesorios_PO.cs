using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraAccesorios
{
    public class ListAccesoriosForCompraAccesorios_PO : PageObject
    {
        private By _inputNombre = By.Id("nombreAccesorio");
        private By _selectCategoria = By.Id("selectCategoria");
        private By _searchButton = By.Id("SearchButton");
        private By _tableAccesorios = By.Id("TableOfAccesorios");
        private By _buyButton = By.Id("BuyButton");
        private By _totalPrice = By.Id("TotalPrice");
        private By _stockMessage = By.Id("StockMessage");
        private By _noResultsMessage = By.Id("NoResultsMessage");
        private By _noStockMessage = By.Id("NoStockMessage");

        public ListAccesoriosForCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private WebDriverWait NewWait(int seconds = 15)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(seconds));
            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementNotInteractableException),
                typeof(InvalidElementStateException));
            return wait;
        }

        // Espera a que el elemento exista, esté visible y habilitado; hace scroll y clic (JS si lo tapa otro elemento).
        private void ClickWhenReady(By by)
        {
            NewWait().Until(d =>
            {
                var el = d.FindElement(by);
                if (!el.Displayed || !el.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
                try
                {
                    el.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].click();", el);
                }
                return true;
            });
        }

        public void SearchAccesorios(string nombre, string categoria = "All")
        {
            WaitForBeingClickable(_inputNombre);
            var input = _driver.FindElement(_inputNombre);
            input.Clear();
            if (!string.IsNullOrEmpty(nombre))
                input.SendKeys(nombre);

            var select = new SelectElement(_driver.FindElement(_selectCategoria));
            select.SelectByValue(categoria);

            string previousTableText = string.Join("|",
                _driver.FindElements(By.CssSelector("#TableOfAccesorios tbody tr")).Select(r => r.Text));

            ClickWhenReady(_searchButton);

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(d =>
            {
                try
                {
                    if (d.FindElements(_noResultsMessage).Any(e => e.Displayed))
                        return true;

                    var newRows = d.FindElements(By.CssSelector("#TableOfAccesorios tbody tr"));
                    string currentTableText = string.Join("|", newRows.Select(r => r.Text));
                    return currentTableText != previousTableText;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public bool CheckListOfAccesorios(List<string[]> expectedAccesorios)
        {
            WaitForBeingVisible(_tableAccesorios);
            return CheckBodyTable(expectedAccesorios, _tableAccesorios);
        }

        public void AddAccesorioToCart(int accesorioId, int cantidad = 1)
        {
            By inputCantidad = By.Id($"cantidad_{accesorioId}");
            By addButton = By.Id($"accesorioToBuy_{accesorioId}");

            // Buscar + escribir en la misma espera: si Blazor repinta, se reintenta
            NewWait().Until(d =>
            {
                var el = d.FindElement(inputCantidad);
                if (!el.Displayed || !el.Enabled) return false;
                el.Clear();
                el.SendKeys(cantidad.ToString());
                el.SendKeys(Keys.Tab); // dispara el onchange de Blazor
                return true;
            });

            ClickWhenReady(addButton);
        }

        public void ChangeCartQuantity(int accesorioId, int nuevaCantidad)
        {
            By inputCart = By.Id($"cantidadCarrito_{accesorioId}");
            NewWait().Until(d =>
            {
                var el = d.FindElement(inputCart);
                if (!el.Displayed || !el.Enabled) return false;
                el.Click();
                el.SendKeys(Keys.Control + "a");
                el.SendKeys(nuevaCantidad.ToString());
                el.SendKeys(Keys.Tab);
                return true;
            });
        }

        public void RemoveAccesorioFromCart(int accesorioId)
        {
            ClickWhenReady(By.Id($"AccesorioSelected_{accesorioId}"));
        }

        public bool IsBuyButtonEnabled()
        {
            WaitForBeingVisible(_buyButton);
            return _driver.FindElement(_buyButton).Enabled;
        }

        public void ClickBuyButton()
        {
            ClickWhenReady(_buyButton);
        }

        public bool CheckTotalPrice(string expectedTotal)
        {
            WaitForBeingVisible(_totalPrice);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                return wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(_totalPrice).Text.Contains(expectedTotal);
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool CheckStockMessage(string expectedMessage)
        {
            WaitForBeingVisible(_stockMessage);
            return _driver.FindElement(_stockMessage).Text.Contains(expectedMessage);
        }

        public bool CheckNoResultsMessage()
        {
            WaitForBeingVisible(_noResultsMessage);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            return wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(_noResultsMessage);
                    return el.Displayed && !string.IsNullOrWhiteSpace(el.Text);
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

        public bool CheckNoStockMessage()
        {
            WaitForBeingVisible(_noStockMessage);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            return wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(_noStockMessage);
                    return el.Displayed && !string.IsNullOrWhiteSpace(el.Text);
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
    }
}