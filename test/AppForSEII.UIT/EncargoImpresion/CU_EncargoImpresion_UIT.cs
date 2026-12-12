using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.EncargoImpresion {
    public class CU_EncargoImpresion_UIT : UC_UIT {

        private SeleccionarPiezas3D_PO _seleccionarPiezasPO;
        private CrearEncargoImpresion_PO _crearEncargoPO;
        private DetalleEncargoImpresion_PO _detalleEncargoPO;

        //datos del usuario del SeedData
        private const string _userEmail = "peter@uclm.es";
        private const string _userPassword = "OtherPass12$";

        //materiales tal y como aparecen en el desplegable, y su id en la base de datos
        private const string _materialPLA = "PLA Premium";
        private const string _materialPLAId = "1";
        private const string _materialABS = "ABS Resistente";
        private const string _materialABSId = "2";

        //datos de las piezas del SeedData (el peso se muestra con coma)
        private const int _pieza1Id = 1;
        private const string _pieza1Nombre = "Soporte para Auriculares";
        private const string _pieza1Peso = "120,5";
        private const string _pieza1Categoria = "HerramientasYAccesorios";

        private const int _pieza2Id = 2;
        private const string _pieza2Nombre = "Figura Dragón Articulado";
        private const string _pieza2Peso = "85";
        private const string _pieza2Categoria = "Decoracion";

        private const int _pieza3Id = 3;
        private const string _pieza3Nombre = "Engranaje Recambio M3";
        private const string _pieza3Peso = "15,2";
        private const string _pieza3Categoria = "Repuestos";

        //datos del formulario del encargo
        private const string _nombre = "Peter";
        private const string _apellidos = "Jackson";
        private const string _direccion = "Calle Universidad 1";
        private const string _telefono = "612345678";
        private const string _descripcion = "Entregar por la tarde";


        public CU_EncargoImpresion_UIT(ITestOutputHelper output) : base(output) {
            _seleccionarPiezasPO = new SeleccionarPiezas3D_PO(_driver, _output);
            _crearEncargoPO = new CrearEncargoImpresion_PO(_driver, _output);
            _detalleEncargoPO = new DetalleEncargoImpresion_PO(_driver, _output);
        }


        private void Precondition_perform_login() {
            Perform_login(_userEmail, _userPassword);
            //esperamos a que aparezca el email del usuario, lo que indica que el login se ha hecho
            _seleccionarPiezasPO.WaitForBeingVisible(By.LinkText(_userEmail));
        }

        private void InitialStepsForEncargoImpresion() {
            Precondition_perform_login();
            //navegamos a la página de seleccionar piezas usando el menú
            _seleccionarPiezasPO.WaitForBeingClickable(By.Id("EncargarImpresion3D"));
            _driver.FindElement(By.Id("EncargarImpresion3D")).Click();
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_Precondicion_SinLogin_RedirigeALogin() {
            //Act: intentamos entrar en la página sin haber hecho login
            _driver.Navigate().GoToUrl(_URI + "encargoimpresion/seleccionarpiezas3d");

            //Assert: nos debe mandar a la página de login
            _seleccionarPiezasPO.WaitForBeingVisible(By.Name("Input.Email"));
            Assert.Contains("Account/Login", _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_2_FlujoBasico_ListadoInicialDePiezas() {
            //Arrange: las piezas se muestran ordenadas por categoría
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Nombre, _pieza2Peso, _pieza2Categoria },
                new string[] { _pieza3Nombre, _pieza3Peso, _pieza3Categoria },
                new string[] { _pieza1Nombre, _pieza1Peso, _pieza1Categoria }
            };

            //Act
            InitialStepsForEncargoImpresion();

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckListOfPiezas(expectedPiezas));
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(0));
            Assert.True(_seleccionarPiezasPO.CheckEncargarDisabled());
        }

        [Theory]
        [InlineData("Dragón", "", _pieza2Nombre, _pieza2Peso, _pieza2Categoria)]
        [InlineData("", "Repuestos", _pieza3Nombre, _pieza3Peso, _pieza3Categoria)]
        [InlineData("Soporte", "HerramientasYAccesorios", _pieza1Nombre, _pieza1Peso, _pieza1Categoria)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_3_FlujoAlternativo_FiltrarPiezas(string filtroNombre, string filtroCategoria,
            string nombreEsperado, string pesoEsperado, string categoriaEsperada) {
            //Arrange
            var expectedPiezas = new List<string[]> {
                new string[] { nombreEsperado, pesoEsperado, categoriaEsperada }
            };
            InitialStepsForEncargoImpresion();

            //Act
            _seleccionarPiezasPO.FilterPiezas(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckListOfPiezas(expectedPiezas));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_4_FlujoAlternativo_FiltrarSinResultados() {
            //Arrange
            InitialStepsForEncargoImpresion();

            //Act: buscamos una pieza que no existe
            _seleccionarPiezasPO.FilterPiezas("PiezaInexistenteXYZ", "");

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNoPiezasMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_FlujoAlternativo_AnadirYQuitarPiezasDelCarrito() {
            //Arrange
            InitialStepsForEncargoImpresion();

            //Act: añadimos el Dragón con PLA (85 g x 0,03 €/g = 2,55 €)
            _seleccionarPiezasPO.SelectPiezas(_materialPLA, new List<string> { _pieza2Nombre });

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(1));
            Assert.False(_seleccionarPiezasPO.CheckEncargarDisabled());
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("2,55"));

            //Act: añadimos el Soporte con ABS (120,5 g x 0,04 €/g = 4,82 €)
            _seleccionarPiezasPO.SelectPiezas(_materialABS, new List<string> { _pieza1Nombre });

            //Assert: 2,55 + 4,82 = 7,37 €
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(2));
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("7,37"));

            //Act: quitamos el Dragón del carrito
            _seleccionarPiezasPO.ModifyEncargoCart(_pieza2Id);

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(1));
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("4,82"));

            //Act: quitamos el Soporte del carrito
            _seleccionarPiezasPO.ModifyEncargoCart(_pieza1Id);

            //Assert: el carrito queda vacío y no se puede encargar
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(0));
            Assert.True(_seleccionarPiezasPO.CheckEncargarDisabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_6_FlujoAlternativo_FormularioVacio_MuestraErrores() {
            //Arrange: añadimos una pieza y vamos al formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(_materialPLA, new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //los errores deben mencionar los campos obligatorios
            var expectedErrors = new List<string> {
                "NombreCliente", "ApellidosCliente", "DireccionEnvio", "NumeroTelefono"
            };

            //Act: confirmamos sin rellenar nada
            _crearEncargoPO.PressConfirmarEncargo();

            //Assert: salen los errores y seguimos en la misma página
            Assert.True(_crearEncargoPO.CheckValidationErrors(expectedErrors));
            Assert.Contains("encargoimpresion/crearencargoimpresion", _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_7_FlujoAlternativo_ModificarPiezas_ConservaDatos() {
            //Arrange: añadimos el Dragón y rellenamos el formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(_materialPLA, new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Tarjeta de Crédito", _descripcion);

            //en la tabla del formulario se muestran el id de la pieza y el id del material
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Id.ToString(), _materialPLAId },
                new string[] { _pieza1Id.ToString(), _materialABSId }
            };

            //Act: volvemos atrás, añadimos el Soporte y volvemos al formulario
            _crearEncargoPO.PressModificarPiezas();
            _seleccionarPiezasPO.SelectPiezas(_materialABS, new List<string> { _pieza1Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //Assert: los datos escritos se conservan y están las dos piezas
            Assert.Equal(_nombre, _crearEncargoPO.GetNombre());
            Assert.Equal(_apellidos, _crearEncargoPO.GetApellidos());
            Assert.Equal(_direccion, _crearEncargoPO.GetDireccion());
            Assert.Equal(_telefono, _crearEncargoPO.GetTelefono());
            Assert.True(_crearEncargoPO.CheckListOfPiezasEncargo(expectedPiezas));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_8_FlujoBasico_EncargoCompleto_MuestraDetalle() {
            //Arrange: añadimos el Dragón con PLA y el Soporte con ABS
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(_materialPLA, new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.SelectPiezas(_materialABS, new List<string> { _pieza1Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //en el detalle se muestra: pieza, categoría, peso y cantidad
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Nombre, _pieza2Categoria, _pieza2Peso, "2" },
                new string[] { _pieza1Nombre, _pieza1Categoria, _pieza1Peso, "1" }
            };

            //Act: pedimos 2 Dragones, rellenamos el formulario y confirmamos
            _crearEncargoPO.ChangeCantidad(_pieza2Id, 2);
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Bizum", _descripcion);
            _crearEncargoPO.PressConfirmarEncargo();

            //Assert: total = 2 x 2,55 + 4,82 = 9,92 €
            Assert.True(_detalleEncargoPO.CheckEncargoDetail(_nombre, _apellidos, _direccion, _telefono, "Bizum", _descripcion));
            Assert.True(_detalleEncargoPO.CheckListOfPiezasEncargadas(expectedPiezas));
            Assert.True(_detalleEncargoPO.CheckTotalPrice("9,92"));
        }

    }
}