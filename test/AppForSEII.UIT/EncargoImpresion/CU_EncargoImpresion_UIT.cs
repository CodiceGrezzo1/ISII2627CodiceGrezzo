using System.Security.Cryptography.X509Certificates;
using AppForSEII.UIT.Shared;
using Microsoft.Data.SqlClient;
using OpenQA.Selenium;

namespace AppForSEII.UIT.EncargoImpresion {
    public class CU_EncargoImpresion_UIT : UC_UIT {

        private SeleccionarPiezas3D_PO _seleccionarPiezasPO;
        private CrearEncargoImpresion_PO _crearEncargoPO;
        private DetalleEncargoImpresion_PO _detalleEncargoPO;

        //datos del usuario del SeedData
        private const string _userEmail = "peter@uclm.es";
        private const string _userPassword = "OtherPass12$";

        //[NUEVO] cadena de conexión a la base de datos que usa la API, para actualizar el stock desde los tests
        private const string _connectionString =
            "Server=localhost\\SQLEXPRESS;Initial Catalog=AppForSEII_Web-26-27;Integrated Security=True;TrustServerCertificate=True";

        //materiales tal y como aparecen en la web
        private const string _materialPLA = "PLA Premium";
        private const string _materialABS = "ABS Resistente";
        //[NUEVO] material barato con poco stock, para las pruebas de disponibilidad
        private const string _materialResina = "Resina Económica";
        private const string _sinMaterial = "Sin material disponible";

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

        //pieza que solo admite resina (FA 2.2)
        private const int _pieza4Id = 4;
        private const string _pieza4Nombre = "Maqueta Catedral";
        private const string _pieza4Peso = "400";
        private const string _pieza4Categoria = "MiniaturasYMaquetas";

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


        //[NUEVO] ejecuta un UPDATE en la base de datos para poner el stock (en gramos) de un material
        private void ActualizarStockMaterial(string nombreMaterial, decimal stockGramos) {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE Materiales SET StockGramos = @stock WHERE Nombre = @nombre", connection);
            command.Parameters.AddWithValue("@stock", stockGramos);
            command.Parameters.AddWithValue("@nombre", nombreMaterial);
            command.ExecuteNonQuery();
        }

        //[NUEVO] deja el stock de los materiales como en el SeedData,
        //para que cada test empiece siempre con los mismos datos
        private void RestaurarStockInicial() {
            ActualizarStockMaterial(_materialPLA, 5000m);
            ActualizarStockMaterial(_materialABS, 3000m);
            ActualizarStockMaterial(_materialResina, 50m);
        }

        private void Precondition_perform_login() {
            Perform_login(_userEmail, _userPassword);
            //esperamos a que aparezca el email del usuario, lo que indica que el login se ha hecho
            _seleccionarPiezasPO.WaitForBeingVisible(By.LinkText(_userEmail));
        }

        //[NUEVO] navegamos a la página de seleccionar piezas usando el menú
        private void IrASeleccionarPiezas() {
            _seleccionarPiezasPO.WaitForBeingClickable(By.Id("EncargarImpresion3D"));
            _driver.FindElement(By.Id("EncargarImpresion3D")).Click();
        }

        private void InitialStepsForEncargoImpresion() {
            //[NUEVO] cada test empieza con el stock del SeedData
            RestaurarStockInicial();
            Precondition_perform_login();
            IrASeleccionarPiezas();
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
        public void UC3_2_FlujoPrincipal_Paso2_ListaPiezas_FA5_FinalizarDesactivado() {
            //Arrange: las piezas se muestran ordenadas por categoría, con su material por defecto
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Nombre, _pieza2Peso, _pieza2Categoria, _materialPLA },
                new string[] { _pieza4Nombre, _pieza4Peso, _pieza4Categoria, _sinMaterial },
                new string[] { _pieza3Nombre, _pieza3Peso, _pieza3Categoria, _materialABS },
                new string[] { _pieza1Nombre, _pieza1Peso, _pieza1Categoria, _materialPLA }
            };

            //Act
            InitialStepsForEncargoImpresion();

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckListOfPiezas(expectedPiezas));
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(0));
            //FA 5: sin piezas seleccionadas no se puede continuar
            Assert.True(_seleccionarPiezasPO.CheckEncargarDisabled());
        }

        [Theory]
        [InlineData("Dragón", "", _pieza2Nombre, _pieza2Peso, _pieza2Categoria, _materialPLA)]
        [InlineData("", "Repuestos", _pieza3Nombre, _pieza3Peso, _pieza3Categoria, _materialABS)]
        [InlineData("Soporte", "HerramientasYAccesorios", _pieza1Nombre, _pieza1Peso, _pieza1Categoria, _materialPLA)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_3_FA2_3_FiltrarPorNombreYCategoria(string filtroNombre, string filtroCategoria,
            string nombreEsperado, string pesoEsperado, string categoriaEsperada, string materialEsperado) {
            //Arrange
            var expectedPiezas = new List<string[]> {
                new string[] { nombreEsperado, pesoEsperado, categoriaEsperada, materialEsperado }
            };
            InitialStepsForEncargoImpresion();

            //Act
            _seleccionarPiezasPO.FilterPiezas(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckListOfPiezas(expectedPiezas));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_4_FA2_3_FiltrarSinResultados() {
            //Arrange
            InitialStepsForEncargoImpresion();

            //Act: buscamos una pieza que no existe
            _seleccionarPiezasPO.FilterPiezas("PiezaInexistenteXYZ", "");

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNoPiezasMessage());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_FlujoPrincipal_Paso3_ActualizaArticulosYPrecio() {
            //Arrange
            InitialStepsForEncargoImpresion();

            //Act: añadimos el Dragón (85 g x 0,03 €/g de PLA = 2,55 €)
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre });

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(1));
            Assert.False(_seleccionarPiezasPO.CheckEncargarDisabled());
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("2,55"));

            //Act: añadimos el Soporte (120,5 g x 0,03 €/g de PLA = 3,615 €)
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza1Nombre });

            //Assert: 2,55 + 3,615 = 6,17 €
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(2));
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("6,17"));

            //Act: quitamos el Dragón del carrito
            _seleccionarPiezasPO.ModifyEncargoCart(_pieza2Id);

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(1));
            Assert.True(_seleccionarPiezasPO.CheckEncargoCart("3,62"));

            //Act: quitamos el Soporte del carrito
            _seleccionarPiezasPO.ModifyEncargoCart(_pieza1Id);

            //Assert: el carrito queda vacío y no se puede continuar (FA 5)
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(0));
            Assert.True(_seleccionarPiezasPO.CheckEncargarDisabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_6_FA7_1_FaltaDatoObligatorio_NotificaYMantieneDatos() {
            //Arrange: añadimos una pieza y vamos al formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //Act: rellenamos todo menos el teléfono y confirmamos
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, "", "Bizum", _descripcion);
            _crearEncargoPO.PressConfirmarEncargo();

            //Assert: se notifica el campo obligatorio que falta
            Assert.True(_crearEncargoPO.CheckValidationErrors(new List<string> { "NumeroTelefono" }));
            //seguimos en el paso 5
            Assert.Contains("encargoimpresion/crearencargoimpresion", _driver.Url);
            //y se mantienen los datos que ya se habían escrito
            Assert.Equal(_nombre, _crearEncargoPO.GetNombre());
            Assert.Equal(_apellidos, _crearEncargoPO.GetApellidos());
            Assert.Equal(_direccion, _crearEncargoPO.GetDireccion());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_7_FA7_2_ModificarPiezasSinPerderDatos() {
            //Arrange: añadimos el Dragón y rellenamos el formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Tarjeta de Crédito", _descripcion);

            //en la tabla del formulario se muestran el nombre y la categoría de cada pieza
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Nombre, _pieza2Categoria },
                new string[] { _pieza1Nombre, _pieza1Categoria }
            };

            //Act: volvemos atrás, añadimos el Soporte y volvemos al formulario
            _crearEncargoPO.PressModificarPiezas();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza1Nombre });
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
        public void UC3_8_FlujoPrincipal_EncargoCompleto() {
            //Arrange: añadimos el Dragón y el Soporte (los dos con PLA, su material por defecto)
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre, _pieza1Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //en el detalle se muestra: pieza, material, categoría, peso y cantidad
            var expectedPiezas = new List<string[]> {
                new string[] { _pieza2Nombre, _materialPLA, _pieza2Categoria, _pieza2Peso, "2" },
                new string[] { _pieza1Nombre, _materialPLA, _pieza1Categoria, _pieza1Peso, "1" }
            };

            //Act: pedimos 2 Dragones, rellenamos el formulario y confirmamos
            _crearEncargoPO.ChangeCantidad(_pieza2Id, 2);
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Bizum", _descripcion);
            _crearEncargoPO.PressConfirmarEncargo();

            //Assert: total = 2 x 2,55 + 3,615 = 8,715 → 8,72 €
            //(el método de pago se muestra tal y como lo devuelve la API: "bizum")
            Assert.True(_detalleEncargoPO.CheckEncargoDetail(_nombre, _apellidos, _direccion, _telefono, "bizum", _descripcion));
            Assert.True(_detalleEncargoPO.CheckListOfPiezasEncargadas(expectedPiezas));
            Assert.True(_detalleEncargoPO.CheckTotalPrice("8,72"));
        }

        //[NUEVO] prueba de disponibilidad: actualizamos el stock de la resina en la base de datos
        //y comprobamos qué material por defecto se muestra para el Soporte (120,5 g)
        [Theory]
        [InlineData(50, _materialPLA)]       //sin stock suficiente de resina → el siguiente más barato (PLA)
        [InlineData(500, _materialResina)]   //con stock suficiente de resina → la resina, que es la más barata
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_9_FA2_1_MaterialPorDefectoSegunDisponibilidad(int stockResina, string materialEsperado) {
            //Arrange: ponemos en la base de datos el stock de resina de este caso
            RestaurarStockInicial();
            ActualizarStockMaterial(_materialResina, stockResina);

            //Act
            Precondition_perform_login();
            IrASeleccionarPiezas();

            //Assert
            Assert.True(_seleccionarPiezasPO.CheckMaterialPorDefecto(_pieza1Nombre, materialEsperado));
        }

        //[NUEVO] prueba de disponibilidad: actualizamos el stock de la resina en la base de datos
        //y comprobamos si la Maqueta (400 g, solo admite resina) se puede encargar o no
        [Theory]
        [InlineData(0, false)]     //sin resina → no hay material disponible y se notifica al usuario
        [InlineData(500, true)]    //con resina suficiente → la maqueta tiene material y se puede añadir
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_10_FA2_2_DisponibilidadDeMaterial(int stockResina, bool disponible) {
            //Arrange: ponemos en la base de datos el stock de resina de este caso
            RestaurarStockInicial();
            ActualizarStockMaterial(_materialResina, stockResina);

            //Act
            Precondition_perform_login();
            IrASeleccionarPiezas();

            //Assert
            if (disponible) {
                //la maqueta usa la resina y se puede añadir al encargo
                Assert.True(_seleccionarPiezasPO.CheckMaterialPorDefecto(_pieza4Nombre, _materialResina));
                Assert.False(_seleccionarPiezasPO.CheckAddDisabled(_pieza4Nombre));
            }
            else {
                //se avisa de que no hay material disponible y no se puede añadir
                Assert.True(_seleccionarPiezasPO.CheckNoMaterial(_pieza4Id));
                Assert.True(_seleccionarPiezasPO.CheckAddDisabled(_pieza4Nombre));
            }
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_11_FA7_3_CambiarMaterial_ActualizaPrecios() {
            //Arrange: añadimos el Dragón (con PLA por defecto) y vamos al formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //con PLA: 85 g x 0,03 €/g = 2,55 €
            Assert.True(_crearEncargoPO.CheckPrecioUnidad(_pieza2Id, "2,55"));
            Assert.True(_crearEncargoPO.CheckTotalPrice("2,55"));

            //Act: cambiamos el material del Dragón a ABS
            _crearEncargoPO.SelectMaterial(_pieza2Id, _materialABS);

            //Assert: con ABS, 85 g x 0,04 €/g = 3,40 €, y el total se actualiza
            Assert.True(_crearEncargoPO.CheckPrecioUnidad(_pieza2Id, "3,40"));
            Assert.True(_crearEncargoPO.CheckTotalPrice("3,40"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_12_FA7_4_FaltaMaterial_NotificaYVuelveASeleccion() {
            //Arrange: añadimos el Dragón y vamos al formulario
            InitialStepsForEncargoImpresion();
            _seleccionarPiezasPO.SelectPiezas(new List<string> { _pieza2Nombre });
            _seleccionarPiezasPO.EncargarPiezas();

            //Act: pedimos 100 Dragones (100 x 85 g = 8.500 g de PLA, y solo hay 5.000 g) y confirmamos
            _crearEncargoPO.ChangeCantidad(_pieza2Id, 100);
            _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Bizum", _descripcion);
            _crearEncargoPO.PressConfirmarEncargo();

            //Assert: se notifica que falta material
            Assert.Contains($"No hay material suficiente de {_materialPLA}", _seleccionarPiezasPO.GetMessageError());
            //se vuelve a la vista de selección de piezas
            Assert.Contains("encargoimpresion/seleccionarpiezas3d", _driver.Url);
            //y no se pierden las piezas seleccionadas
            Assert.True(_seleccionarPiezasPO.CheckNumPiezasSeleccionadas(1));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]

         public void UC3_13_FA7_3_Añadirpiezas_eliminar_una_y_seguirconflujoNormal() {
            //Arrange
            InitialStepsForEncargoImpresion();
        var expectedPiezas = new List<string[]> {
            
                new string[] { _pieza2Nombre, _materialPLA, _pieza2Categoria, _pieza2Peso, "1" },
                
            };
        
        //Act
        _seleccionarPiezasPO.FilterPiezas("",_pieza1Categoria);
        _seleccionarPiezasPO.SelectPiezas(new List<string>{_pieza1Nombre});
        
        _seleccionarPiezasPO.FilterPiezas(_pieza2Nombre,"");
        _seleccionarPiezasPO.SelectPiezas(new List<string>{_pieza2Nombre});

        _seleccionarPiezasPO.EncargarPiezas();

        IrASeleccionarPiezas();

        _seleccionarPiezasPO.ModifyEncargoCart(_pieza1Id);
        _seleccionarPiezasPO.EncargarPiezas();

        _crearEncargoPO.FillInEncargoInfo(_nombre, _apellidos, _direccion, _telefono, "Bizum", _descripcion);
        _crearEncargoPO.PressConfirmarEncargo();


         //Assert
            Assert.True(_detalleEncargoPO.CheckEncargoDetail(_nombre, _apellidos, _direccion, _telefono, "bizum", _descripcion));
            Assert.True(_detalleEncargoPO.CheckListOfPiezasEncargadas(expectedPiezas));
            Assert.True(_detalleEncargoPO.CheckTotalPrice("2,55"));

         }

    }
}