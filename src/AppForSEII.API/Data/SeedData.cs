using AppForSEII.API.Models;

namespace AppForSEII.API.Data {
    public class SeedData {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger) {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");
            }

            // Si peter@uclm.es se creó en su día como usuario normal, lo dejamos como Cliente
            // (la compra de modelos 3D busca al cliente con OfType<Cliente>()). Si ya es Cliente no hace nada.
            try {
                dbContext.Database.ExecuteSqlRaw(
                    "UPDATE AspNetUsers SET Discriminator = 'Cliente' WHERE UserName = 'peter@uclm.es' AND Discriminator <> 'Cliente'");
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred fixing the type of the user peter@uclm.es.");
            }

            // ---> AQUÍ LLAMAMOS A TU MÉTODO PARA LAS IMPRESORAS <---
            try {
                SeedImpresoras3D(dbContext);
            }
            catch (Exception ex) {
                dbContext.ChangeTracker.Clear();
                logger.LogError(ex, "An error occurred seeding the 3D Printers in the Database.");
            }
            // --- NUEVO: Seeding de Piezas3D y Materiales ---
            try {
                SeedPiezas3D(dbContext);
            }
            catch (Exception ex) {
                dbContext.ChangeTracker.Clear();
                logger.LogError(ex, "An error occurred seeding the Piezas3D in the Database.");
            }
             // ---> AQUÍ LLAMAMOS A TU MÉTODO PARA LOS MODELOS 3D <---
            try {
                SeedModelos3D(dbContext);
            }
            catch (Exception ex) {
                dbContext.ChangeTracker.Clear();
                logger.LogError(ex, "An error occurred seeding the Modelos3D in the Database.");
            }
             // ---> AQUÍ LLAMAMOS A TU MÉTODO PARA LOS ACCESORIOS <---
            try {
                SeedAccesorios(dbContext);
            }
            catch (Exception ex) {
                dbContext.ChangeTracker.Clear();
                logger.LogError(ex, "An error occurred seeding the Accesorios in the Database.");
            }
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles) {
            foreach (string roleName in roles) {
                if (!roleManager.RoleExistsAsync(roleName).Result) {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles) {
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null) {
                ApplicationUser user = new Cliente("1", "Elena", "Navarro Martínez", "elena@uclm.es", "Avda. España s/n, Albacete");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    userManager.AddToRoleAsync(user, roles[0]).Wait();
                }
            }

            if (userManager.FindByNameAsync("peter@uclm.es").Result == null) {
                    Cliente user = new Cliente {
                        Id = "3",
                        Name = "Peter",
                        Surname = "Jackson",
                        UserName = "peter@uclm.es",
                        Email = "peter@uclm.es",
                        EmailConfirmed = true
                    };

                    var result = userManager.CreateAsync(user, "OtherPass12$");
                    result.Wait();

                    if (result.IsCompletedSuccessfully) {
                        userManager.AddToRoleAsync(user, roles[2]).Wait();
                    }
            }
        }
         
public static void SeedModelos3D(ApplicationDbContext dbContext)
{
    if (!dbContext.Modelos3D.Any())
    {
        if (!dbContext.LicenciasModelo3D.Any())
        {
            dbContext.LicenciasModelo3D.AddRange(
                new LicenciaModelo3D { Nombre = "Licencia Personal", FechaExpiracion = DateTime.Now.AddYears(1) },
                new LicenciaModelo3D { Nombre = "Licencia Comercial", FechaExpiracion = DateTime.Now.AddYears(2) },
                // Licencia que expira en menos de un mes: sirve para el flujo alternativo 7.4 (aviso de caducidad)
                new LicenciaModelo3D { Nombre = "Licencia Temporal", FechaExpiracion = DateTime.Now.AddDays(25) }
            );
            dbContext.SaveChanges();
        }

        var licencias = dbContext.LicenciasModelo3D.ToList();

       var modelo1 = new Modelo3D { Nombre = "Jarrón Decorativo Moderno", Categoria = "Decoración", Formato = FormatoModelo3D.STL, Precio = 12.50m, LicenciaModelo3D = licencias[0] };
var modelo2 = new Modelo3D { Nombre = "Soporte para Auriculares Magsafe", Categoria = "Accesorios", Formato = FormatoModelo3D.OBJ, Precio = 24.99m, LicenciaModelo3D = licencias[0] };
var modelo3 = new Modelo3D { Nombre = "Figura Dragón Articulado", Categoria = "Juegos y Figuras", Formato = FormatoModelo3D.TresMF, Precio = 8.50m, LicenciaModelo3D = licencias[1] };
var modelo4 = new Modelo3D { Nombre = "Engranaje de Recambio M3", Categoria = "Repuestos", Formato = FormatoModelo3D.STL, Precio = 4.75m, LicenciaModelo3D = licencias[1] };
        // Modelo con la licencia que caduca pronto (la categoría "Temporal" hace que salga el último de la lista)
        var licenciaTemporal = licencias.First(l => l.Nombre == "Licencia Temporal");
        var modelo5 = new Modelo3D { Nombre = "Plantilla Navideña Temporal", Categoria = "Temporal", Formato = FormatoModelo3D.STL, Precio = 3.99m, LicenciaModelo3D = licenciaTemporal };
        dbContext.Modelos3D.AddRange(modelo1, modelo2, modelo3, modelo4, modelo5);
        dbContext.SaveChanges();
    }
}

        // -- MÉTODO PARA CREAR IMPRESORAS 3D --
        public static void SeedImpresoras3D(ApplicationDbContext dbContext)
        {
            // Comprobamos si ya existen impresoras 3D en la BD para evitar duplicados
            if (!dbContext.Impresoras3D.Any())
            {
                var impresora1 = new Impresora3D
                {
                    Nombre = "Creality Ender 3 V2",
                    Modelo = "Ender 3 V2",
                    Tipo = TipoImpresora.Filamento,
                    Descripcion = "Impresora de filamento ideal para prototipado rápido y principiantes.",
                    PrecioKilovatioHora = 0.15m,
                    PrecioReserva = 10.50m
                };

                var impresora2 = new Impresora3D
                {
                    Nombre = "Elegoo Mars 3 Pro",
                    Modelo = "Mars 3 Pro",
                    Tipo = TipoImpresora.Resina, 
                    Descripcion = "Impresora de resina de alta precisión, perfecta para miniaturas.",
                    PrecioKilovatioHora = 0.12m,
                    PrecioReserva = 15.00m
                };

                var impresora3 = new Impresora3D
                {
                    Nombre = "Prusa i3 MK3S+",
                    Modelo = "i3 MK3S+",
                    Tipo = TipoImpresora.Filamento,
                    Descripcion = "Impresora FDM de grado profesional, muy fiable y robusta.",
                    PrecioKilovatioHora = 0.18m,
                    PrecioReserva = 25.00m
                };

                var impresora4 = new Impresora3D
                {
                    Nombre = "Anycubic Photon Mono X",
                    Modelo = "Photon Mono X",
                    Tipo = TipoImpresora.Resina,
                    Descripcion = "Impresora de resina de gran formato y alta velocidad de impresión.",
                    PrecioKilovatioHora = 0.20m,
                    PrecioReserva = 20.75m
                };

                // Añadir a la base de datos y guardar
                dbContext.Impresoras3D.AddRange(impresora1, impresora2, impresora3, impresora4);
                dbContext.SaveChanges();
            }
        }
                
            
        

        // --- NUEVO MÉTODO PARA CREAR PIEZAS 3D Y MATERIALES ---
         public static void SeedPiezas3D(ApplicationDbContext dbContext) {
            // Comprobamos si ya existen piezas en la BD para evitar duplicados
            if (!dbContext.Piezas3D.Any()) {

                // 1. Crear los materiales
                var matPLA = new Material {
                    Nombre = "PLA Premium",
                    PrecioPorGramo = 0.03m,
                    StockGramos = 5000m
                };

                var matABS = new Material {
                    Nombre = "ABS Resistente",
                    PrecioPorGramo = 0.04m,
                    StockGramos = 3000m
                };

                // material más barato pero con muy poco stock, para probar los flujos alternativos 2.1 y 2.2
                var matResina = new Material {
                    Nombre = "Resina Económica",
                    PrecioPorGramo = 0.02m,
                    StockGramos = 50m
                };

                dbContext.Materiales.AddRange(matPLA, matABS, matResina);

                // 2. Crear las piezas asociándolas con sus materiales válidos y su categoría

                // FA 2.1: la resina es la más barata pero no tiene stock para 120,5 g,
                // así que su material por defecto será el siguiente más barato (PLA)
                var pieza1 = new Pieza3D {
                    Nombre = "Soporte para Auriculares",
                    Peso = 120.5m,
                    Categoria = CategoriaPieza.HerramientasYAccesorios,
                    MaterialesValidos = new HashSet<Material> { matPLA, matABS, matResina }
                };

                // FA 7.3: admite PLA y ABS, así que en el formulario se le puede cambiar el material
                var pieza2 = new Pieza3D {
                    Nombre = "Figura Dragón Articulado",
                    Peso = 85.0m,
                    Categoria = CategoriaPieza.Decoracion,
                    MaterialesValidos = new HashSet<Material> { matPLA, matABS }
                };

                var pieza3 = new Pieza3D {
                    Nombre = "Engranaje Recambio M3",
                    Peso = 15.2m,
                    Categoria = CategoriaPieza.Repuestos,
                    MaterialesValidos = new HashSet<Material> { matABS }
                };

                // FA 2.2: solo admite resina y no hay stock suficiente para 400 g,
                // así que no tendrá material disponible y la web avisará al cliente
                var pieza4 = new Pieza3D {
                    Nombre = "Maqueta Catedral",
                    Peso = 400.0m,
                    Categoria = CategoriaPieza.MiniaturasYMaquetas,
                    MaterialesValidos = new HashSet<Material> { matResina }
                };

                dbContext.Piezas3D.AddRange(pieza1, pieza2, pieza3, pieza4);

                // 3. Guardar cambios en la base de datos
                dbContext.SaveChanges();
            }
        }
        


        // --- NUEVO MÉTODO PARA CREAR ACCESORIOS ---
        public static void SeedAccesorios(ApplicationDbContext dbContext) {
            // Comprobamos si ya existen accesorios en la BD para evitar duplicados
            if (!dbContext.Accesorios.Any()) {

                // 1. Crear Accesorios asociados con sus atributos (Nombre, Categoria, Compatibilidad, CantidadDisponible, Precio)
                var accesorio1 = new Accesorio {
                    Nombre = "Boquilla de Acero Endurecido 0.4mm",
                    Categoria = CategoriaAccesorio.Boquillas,
                    Compatibilidad = "Creality Ender 3 / Prusa MK3",
                    CantidadDisponible = 25,
                    Precio = 12.50m
                };

                var accesorio2 = new Accesorio {
                    Nombre = "Base Magnética PEI Texturizada",
                    Categoria = CategoriaAccesorio.BasesImpresion, // Corregido: BasesImpresion con una sola 'b'
                    Compatibilidad = "Bambu Lab X1 / P1P",
                    CantidadDisponible = 10,
                    Precio = 29.99m
                };

                var accesorio3 = new Accesorio {
                    Nombre = "Kit de Limpieza de Boquillas y Pinzas",
                    Categoria = CategoriaAccesorio.KitsLimpieza,
                    Compatibilidad = "Universal",
                    CantidadDisponible = 50,
                    Precio = 8.75m
                };

                dbContext.Accesorios.AddRange(accesorio1, accesorio2, accesorio3);

                // 2. Guardar cambios en la base de datos
                dbContext.SaveChanges();
            }
        }


    }
}