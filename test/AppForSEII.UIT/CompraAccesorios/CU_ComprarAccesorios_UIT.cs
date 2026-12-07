using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.CompraAccesorios
{
    public class CU_ComprarAccesorios_UIT : UC_UIT
    {
        private readonly ListAccesoriosForCompraAccesorios_PO _listPO;
        private readonly CreateCompraAccesorios_PO _createPO;
        private readonly DetailsCompraAccesorios_PO _detailsPO;

        private const string _userEmail = "peter@uclm.es";
        private const string _userPassword = "OtherPass12$";
        private const string _listUrl = "compraaccesorios/listaccesoriosforcompraaccesorios";

        // Datos exactos de SeedData.cs
        private const int _acc1Id = 1;
        private const string _acc1Nombre = "Boquilla de Acero Endurecido 0.4mm";
        private const string _acc1Categoria = "Boquillas";
        private const string _acc1Compatibilidad = "Creality Ender 3 / Prusa MK3";
        private const string _acc1Stock = "25";

        private const int _acc2Id = 2;
        private const string _acc2Nombre = "Base Magnética PEI Texturizada";
        private const string _acc2Categoria = "BasesImpresion";
        private const string _acc2Compatibilidad = "Bambu Lab X1 / P1P";
        private const string _acc2Stock = "10";

        private const int _acc3Id = 3;
        private const string _acc3Nombre = "Kit de Limpieza de Boquillas y Pinzas";
        private const string _acc3Categoria = "KitsLimpieza";
        private const string _acc3Compatibilidad = "Universal";
        private const string _acc3Stock = "50";

        public CU_ComprarAccesorios_UIT(ITestOutputHelper output) : base(output)
        {
            _listPO = new ListAccesoriosForCompraAccesorios_PO(_driver, _output);
            _createPO = new CreateCompraAccesorios_PO(_driver, _output);
            _detailsPO = new DetailsCompraAccesorios_PO(_driver, _output);
        }

        private void LoginAndGoToList()
        {
            Perform_login(_userEmail, _userPassword);
            _listPO.WaitForBeingVisible(By.LinkText(_userEmail));
            _driver.Navigate().GoToUrl(_URI + _listUrl);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_Precondicion_AccesoSinLogin_RedirigeALogin()
        {
            // Act
            _driver.Navigate().GoToUrl(_URI + _listUrl);

            // Assert
            _listPO.WaitForBeingVisible(By.Name("Input.Email"));
            Assert.Contains("Account/Login", _driver.Url);
        }

                [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_2_Flujo2_ListadoInicial_MuestraTodosYBotonDeshabilitado()
        {
            // Arrange
            LoginAndGoToList();
            // El stock de acc1 y acc3 varía porque UC1_9 compra en la BD compartida
            var expected = new List<string[]>
            {
                new[] { _acc2Nombre, _acc2Categoria, _acc2Compatibilidad, _acc2Stock },
                new[] { _acc1Nombre, _acc1Categoria, _acc1Compatibilidad },
                new[] { _acc3Nombre, _acc3Categoria, _acc3Compatibilidad }
            };

            // Assert
            Assert.True(_listPO.CheckListOfAccesorios(expected));
            Assert.False(_listPO.IsBuyButtonEnabled());
        }

        [Theory]
        [InlineData("Boquilla de Acero", "All", _acc1Nombre, _acc1Categoria, _acc1Compatibilidad)]
        [InlineData("", "BasesImpresion", _acc2Nombre, _acc2Categoria, _acc2Compatibilidad)]
        [InlineData("Limpieza", "KitsLimpieza", _acc3Nombre, _acc3Categoria, _acc3Compatibilidad)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_3_Flujo2_2_FiltrarAccesorios_PorNombreYCategoria(
            string filtroNombre, string filtroCategoria,
            string nombreEsp, string catEsp, string compEsp)
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.SearchAccesorios(filtroNombre, filtroCategoria);

            // Assert
            var expected = new List<string[]>
            {
                new[] { nombreEsp, catEsp, compEsp }
            };
            Assert.True(_listPO.CheckListOfAccesorios(expected));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_Flujo2_2_FiltrarSinResultados_MuestraAviso()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.SearchAccesorios("AccesorioInexistenteXYZ", "All");

            // Assert
            Assert.True(_listPO.CheckNoResultsMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_Flujo3_1_SuperarStockDisponible_MuestraAvisoYAjustaMaximo()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddAccesorioToCart(_acc2Id, cantidad: 30);

            // Assert
            Assert.True(_listPO.CheckStockMessage("10"));
            Assert.True(_listPO.IsBuyButtonEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_6_Flujo3_4_5_AnadirModificarYQuitarDelCarrito()
        {
            // Arrange
            LoginAndGoToList();

            // Act
            _listPO.AddAccesorioToCart(_acc1Id, cantidad: 2);

            // Assert
            Assert.True(_listPO.IsBuyButtonEnabled());
            Assert.True(_listPO.CheckTotalPrice("25"));

            // Act
            _listPO.ChangeCartQuantity(_acc1Id, nuevaCantidad: 3);
            Assert.True(_listPO.CheckTotalPrice("37"));

            // Act
            _listPO.RemoveAccesorioFromCart(_acc1Id);

            // Assert
            Assert.False(_listPO.IsBuyButtonEnabled());
            Assert.True(_listPO.CheckTotalPrice("0"));
        }

                [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_Flujo7_1_FormularioVacio_MuestraErroresValidacion()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddAccesorioToCart(_acc1Id, cantidad: 1);
            _listPO.ClickBuyButton();
            _createPO.WaitForBeingVisible(By.Id("ConfirmarYPagar"));
            string urlAntes = _driver.Url;

            // Act
            _createPO.PressConfirmarYPagar();

            // Assert: sigue en el formulario (no navega a Details) y aparece el resumen de validación
            Assert.True(_createPO.CheckValidationError(""));
            Assert.Equal(urlAntes, _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_Flujo7_2_ModificarAccesorios_ConservaDatosYCarrito()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddAccesorioToCart(_acc1Id, cantidad: 1);
            _listPO.ClickBuyButton();
            _createPO.FillFormularioCompra("Peter", "Jackson", "Calle Universidad 1", "612345678", "TarjetaCredito");

            // Act
            _createPO.PressModificarAccesorios();
            _listPO.ClickBuyButton();

            // Assert
            Assert.Equal("Peter", _createPO.GetNombreValue());
            Assert.Equal("Calle Universidad 1", _createPO.GetDireccionValue());
            // La vista pinta: nombre, categoría, compatibilidad, precio unitario y subtotal (1 unidad x 12,5 €)
            var expectedSelected = new List<string[]>
            {
                new[] { _acc1Nombre, _acc1Categoria, _acc1Compatibilidad }
            };
            Assert.True(_createPO.CheckSelectedAccesorios(expectedSelected));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_FlujoBasico_CompraCompleta_MuestraDetails()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddAccesorioToCart(_acc1Id, cantidad: 1);
            _listPO.AddAccesorioToCart(_acc3Id, cantidad: 1);
            _listPO.ClickBuyButton();

            _createPO.FillFormularioCompra("Peter", "Jackson", "Calle Universidad 1", "612345678", "TarjetaCredito");

            // Act
            _createPO.PressConfirmarYPagar();

            // Assert
            Assert.True(_detailsPO.CheckCompraDetails("Peter", "Jackson", "Calle Universidad 1", "612345678", "TarjetaCredito", "21"));
            var expectedPurchased = new List<string[]>
            {
                new[] { _acc1Nombre, _acc1Categoria, _acc1Compatibilidad, "1" },
                new[] { _acc3Nombre, _acc3Categoria, _acc3Compatibilidad, "1" }
            };
            Assert.True(_detailsPO.CheckPurchasedAccesorios(expectedPurchased));
        }

                [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_Flujo5_ModificarCantidad_ActualizaSubtotalYTotal()
        {
            // Arrange
            LoginAndGoToList();
            _listPO.AddAccesorioToCart(_acc1Id, cantidad: 1);
            _listPO.ClickBuyButton();

            // Act
            _createPO.ChangeQuantity(_acc1Id, 3);

            // Assert (3 x 12,5 €)
            Assert.True(_createPO.CheckSubtotal(_acc1Id, "37,5"));
            Assert.True(_createPO.CheckTotalPrice("37,5"));
        }
    }
}