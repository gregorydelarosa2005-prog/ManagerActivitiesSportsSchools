
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;

namespace ManagerActivitiesSportsSchools.Tests
{
    public class Tests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();

            options.AddArgument("--start-maximized");

            options.AcceptInsecureCertificates = true;
            options.AddArgument("--ignore-certificate-errors");

            // Capturar errores de JavaScript del navegador
            options.SetLoggingPreference(
                LogType.Browser,
                LogLevel.All
            );

            driver = new ChromeDriver(options);
        }

        // ==========================================
        // PRUEBA 1: VERIFICAR PÁGINA PRINCIPAL
        // ==========================================

        [Test]
        public void VerificarPaginaPrincipal()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains("Manager Activities")
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(contenido, Does.Contain("Manager Activities"));
            Assert.That(contenido, Does.Contain("Equipos"));
            Assert.That(contenido, Does.Contain("Jugadores"));
            Assert.That(contenido, Does.Contain("Actividades"));
            Assert.That(contenido, Does.Contain("Resultados"));
        }

        // ==========================================
        // PRUEBA 2: VERIFICAR NAVEGACIÓN
        // ==========================================

        [TestCase("Equipos")]
        [TestCase("Jugadores")]
        [TestCase("Actividades")]
        [TestCase("Resultados")]
        public void VerificarNavegacionModulos(string modulo)
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            var elemento = espera.Until(d =>
                d.FindElement(
                    By.XPath($"//*[normalize-space()='{modulo}']")
                )
            );

            elemento.Click();

            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains(modulo)
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(contenido, Does.Contain(modulo));
        }

        // ==========================================
        // PRUEBA 3: REGISTRAR UN EQUIPO
        // ==========================================

        [Test]
        public void RegistrarEquipo()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            // Entrar al módulo Equipos
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//*[normalize-space()='Equipos']")
                )
            ).Click();

            // Abrir formulario de nuevo equipo
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//button[contains(., 'Nuevo equipo')]")
                )
            ).Click();

            // Crear datos únicos
            string nombreEquipo =
                "Equipo QA " + DateTime.Now.ToString("yyyyMMddHHmmss");

            string categoria = "Escolar-Prueba";

            // Localizar campos
            var campoNombre = espera.Until(d =>
                d.FindElement(
                    By.CssSelector("input[placeholder='Ej. Los Tigres']")
                )
            );

            var campoCategoria = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. Sub-17']")
            );

            // Introducir datos
            campoNombre.Clear();
            campoNombre.SendKeys(nombreEquipo);

            campoCategoria.Clear();
            campoCategoria.SendKeys(categoria);

            // Comprobar datos introducidos
            Assert.That(
                campoNombre.GetAttribute("value"),
                Is.EqualTo(nombreEquipo)
            );

            Assert.That(
                campoCategoria.GetAttribute("value"),
                Is.EqualTo(categoria)
            );

            TestContext.WriteLine(
                "EQUIPO: " + nombreEquipo
            );

            TestContext.WriteLine(
                "CATEGORÍA: " + categoria
            );

            TestContext.WriteLine("URL DE REACT: " + driver.Url);

            // Pulsar Guardar
            driver.FindElement(
                By.XPath("//button[normalize-space()='Guardar equipo']")
            ).Click();

            TestContext.WriteLine("BOTÓN GUARDAR PRESIONADO");

            // Esperar la alerta de respuesta
            IAlert alerta = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            // Obtener el mensaje de la aplicación
            string mensaje = alerta.Text;

            TestContext.WriteLine(
                "RESPUESTA DE LA APLICACIÓN: " + mensaje
            );

            // Cerrar alerta
            alerta.Accept();

            // Mostrar errores registrados por Chrome
            var registros = driver.Manage().Logs.GetLog(LogType.Browser);

            foreach (var registro in registros)
            {
                TestContext.WriteLine(
                    "CHROME: " + registro.Message
                );
            }

            // Verificar respuesta exitosa
            Assert.That(
                mensaje,
                Is.EqualTo("Equipo registrado correctamente."),
                "La aplicación no confirmó el registro del equipo."
            );

            // Esperar que aparezca el equipo en la lista
            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains(nombreEquipo)
            );

            // Comprobar información registrada
            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(contenido, Does.Contain(nombreEquipo));
            Assert.That(contenido, Does.Contain(categoria));
        }

        // ==========================================
        // PRUEBA 4: CONSULTAR EQUIPOS REGISTRADOS
        // ==========================================

        [Test]
        public void ConsultarEquipos()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            // Entrar al módulo Equipos
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//*[normalize-space()='Equipos']")
                )
            ).Click();

            // Esperar que aparezca el listado
            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains("Equipos registrados")
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            // Verificar el encabezado
            Assert.That(
                contenido,
                Does.Contain("Equipos registrados")
            );

            // Verificar que se muestran las categorías
            Assert.That(
                contenido,
                Does.Contain("Categoría:")
            );

            // Verificar los botones de cada equipo
            Assert.That(
                contenido,
                Does.Contain("Editar")
            );

            Assert.That(
                contenido,
                Does.Contain("Eliminar")
            );

            // Verificar que se muestra el total de equipos
            Assert.That(
                contenido,
                Does.Match(@"\d+\s+equipos")
            );

            TestContext.WriteLine(
                "CONSULTA DE EQUIPOS REALIZADA CORRECTAMENTE."
            );

            TestContext.WriteLine(
                "EQUIPOS MOSTRADOS: " + contenido
            );
        }


        // ==========================================
        // PRUEBA 5: EDITAR UN EQUIPO
        // ==========================================

        [Test]
        public void EditarEquipo()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            // Entrar al módulo Equipos
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//*[normalize-space()='Equipos']")
                )
            ).Click();

            // Esperar que aparezcan los equipos
            espera.Until(d =>
                d.FindElements(By.CssSelector(".team-item")).Count > 0
            );

            // Seleccionar el primer equipo
            var primerEquipo = driver.FindElements(
                By.CssSelector(".team-item")
            )[0];

            string nombreOriginal = primerEquipo.FindElement(
                By.TagName("strong")
            ).Text;

            // Crear un nuevo nombre
            string nombreActualizado = nombreOriginal + " Editado QA";

            // Pulsar Editar
            primerEquipo.FindElement(
                By.XPath(".//button[contains(., 'Editar')]")
            ).Click();

            // Esperar el formulario de edición
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//h2[normalize-space()='Editar equipo']")
                )
            );

            // Modificar el nombre
            var campoNombre = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. Los Tigres']")
            );

            campoNombre.Clear();
            campoNombre.SendKeys(nombreActualizado);

            // Actualizar equipo
            driver.FindElement(
                By.XPath("//button[normalize-space()='Actualizar equipo']")
            ).Click();

            // Esperar confirmación
            IAlert alerta = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            string mensaje = alerta.Text;

            TestContext.WriteLine(
                "RESPUESTA: " + mensaje
            );

            alerta.Accept();

            // Verificar actualización
            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains(nombreActualizado)
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(
                mensaje,
                Is.EqualTo("Equipo actualizado correctamente.")
            );

            Assert.That(
                contenido,
                Does.Contain(nombreActualizado)
            );

            TestContext.WriteLine(
                "EQUIPO ORIGINAL: " + nombreOriginal
            );

            TestContext.WriteLine(
                "EQUIPO ACTUALIZADO: " + nombreActualizado
            );

            TestContext.WriteLine(
                "EDICIÓN REALIZADA CORRECTAMENTE."
            );
        }


        // ==========================================
        // PRUEBA 6: ELIMINAR UN EQUIPO
        // ==========================================

        [Test]
        public void EliminarEquipo()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            // Entrar al módulo Equipos
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//*[normalize-space()='Equipos']")
                )
            ).Click();

            // Esperar que aparezcan los equipos
            espera.Until(d =>
                d.FindElements(By.CssSelector(".team-item")).Count > 0
            );

            // Seleccionar el primer equipo
            var primerEquipo = driver.FindElements(
                By.CssSelector(".team-item")
            )[0];

            string nombreEquipo = primerEquipo.FindElement(
                By.TagName("strong")
            ).Text;

            // Pulsar Eliminar
            primerEquipo.FindElement(
                By.XPath(".//button[contains(., 'Eliminar')]")
            ).Click();

            // Esperar confirmación del navegador
            IAlert confirmacion = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            // Confirmar eliminación
            confirmacion.Accept();

            // Esperar mensaje de éxito
            IAlert alerta = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            string mensaje = alerta.Text;

            TestContext.WriteLine(
                "RESPUESTA: " + mensaje
            );

            alerta.Accept();

            // Verificar que desaparezca de la lista
            espera.Until(d =>
                !d.FindElement(By.TagName("body")).Text
                    .Contains(nombreEquipo)
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(
                mensaje,
                Is.EqualTo("Equipo eliminado correctamente.")
            );

            Assert.That(
                contenido,
                Does.Not.Contain(nombreEquipo)
            );

            TestContext.WriteLine(
                "EQUIPO ELIMINADO: " + nombreEquipo
            );

            TestContext.WriteLine(
                "ELIMINACIÓN REALIZADA CORRECTAMENTE."
            );
        }


        // ==========================================
        // PRUEBA 7: REGISTRAR UN JUGADOR
        // ==========================================

        [Test]
        public void RegistrarJugador()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            // Entrar al módulo Jugadores
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//*[normalize-space()='Jugadores']")
                )
            ).Click();

            // Abrir formulario
            espera.Until(d =>
                d.FindElement(
                    By.XPath("//button[contains(., 'Nuevo jugador')]")
                )
            ).Click();

            // Crear datos de prueba
            string nombreJugador =
                "Jugador QA " + DateTime.Now.ToString("yyyyMMddHHmmss");

            string edad = "16";

            // Completar nombre
            var campoNombre = espera.Until(d =>
                d.FindElement(
                    By.CssSelector("input[placeholder='Ej. Juan Pérez']")
                )
            );

            campoNombre.SendKeys(nombreJugador);

            // Completar edad
            var campoEdad = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. 16']")
            );

            campoEdad.SendKeys(edad);

            // Seleccionar un equipo existente
            var selectorEquipo = new SelectElement(
                driver.FindElement(By.TagName("select"))
            );

            espera.Until(d =>
                new SelectElement(d.FindElement(By.TagName("select")))
                    .Options.Count > 1
            );

            selectorEquipo = new SelectElement(
                driver.FindElement(By.TagName("select"))
            );

            selectorEquipo.SelectByIndex(1);

            string equipoSeleccionado =
                selectorEquipo.SelectedOption.Text;

            // Verificar datos
            Assert.That(
                campoNombre.GetAttribute("value"),
                Is.EqualTo(nombreJugador)
            );

            Assert.That(
                campoEdad.GetAttribute("value"),
                Is.EqualTo(edad)
            );

            TestContext.WriteLine(
                "JUGADOR: " + nombreJugador
            );

            TestContext.WriteLine(
                "EDAD: " + edad
            );

            TestContext.WriteLine(
                "EQUIPO: " + equipoSeleccionado
            );

            // Guardar jugador
            driver.FindElement(
                By.XPath("//button[normalize-space()='Guardar jugador']")
            ).Click();

            // Esperar confirmación
            IAlert alerta = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            string mensaje = alerta.Text;

            TestContext.WriteLine(
                "RESPUESTA: " + mensaje
            );

            alerta.Accept();

            // Esperar que aparezca en la lista
            espera.Until(d =>
                d.FindElement(By.TagName("body")).Text
                    .Contains(nombreJugador)
            );

            string contenido = driver.FindElement(
                By.TagName("body")
            ).Text;

            Assert.That(
                mensaje,
                Is.EqualTo("Jugador registrado correctamente.")
            );

            Assert.That(
                contenido,
                Does.Contain(nombreJugador)
            );

            Assert.That(
                contenido,
                Does.Contain(equipoSeleccionado.Split('-')[0].Trim())
            );

            TestContext.WriteLine(
                "JUGADOR REGISTRADO CORRECTAMENTE."
            );
        }

        
[Test]
public void ConsultarJugadores()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de jugadores
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Jugadores']"))).Click();

            // Esperar a que aparezcan los jugadores
            var jugadores = espera.Until(d =>
            {
                var elementos = d.FindElements(By.CssSelector(".team-item"));
                return elementos.Count > 0 ? elementos : null;
            });

            // Verificar que existen jugadores registrados
            Assert.That(jugadores.Count, Is.GreaterThan(0));

            // Verificar que los jugadores tienen nombre visible
            foreach (var jugador in jugadores)
            {
                Assert.That(
                    jugador.FindElement(By.TagName("strong")).Text,
                    Is.Not.Empty
                );
            }

            TestContext.WriteLine(
                "Consulta de jugadores realizada correctamente. Total: " + jugadores.Count
            );
        }

        [Test]
        public void EditarJugador()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de jugadores
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Jugadores']"))).Click();

            // Esperar a que aparezcan los jugadores
            var primerJugador = espera.Until(d =>
            {
                var elementos = d.FindElements(By.CssSelector(".team-item"));
                return elementos.Count > 0 ? elementos[0] : null;
            });

            // Obtener el nombre actual
            string nombreAnterior = primerJugador.FindElement(
                By.TagName("strong")).Text;

            // Seleccionar el jugador para editar
            primerJugador.FindElement(
                By.XPath(".//button[contains(., 'Editar')]")).Click();

            // Modificar el nombre
            var campoNombre = espera.Until(d =>
                d.FindElement(By.CssSelector(
                    "input[placeholder='Ej. Juan Pérez']")));

            campoNombre.Clear();

            string nombreNuevo = nombreAnterior + " Editado QA";
            campoNombre.SendKeys(nombreNuevo);

            // Guardar los cambios
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Actualizar jugador']")).Click();

            // Aceptar alerta de confirmación
            IAlert alerta = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            string mensaje = alerta.Text;
            alerta.Accept();

            // Comprobar que el cambio se guardó
            espera.Until(d => d.PageSource.Contains(nombreNuevo));

            Assert.That(driver.PageSource, Does.Contain(nombreNuevo));

            TestContext.WriteLine("Jugador actualizado correctamente.");
            TestContext.WriteLine("Mensaje: " + mensaje);
        }

        [Test]
        public void EliminarJugador()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de jugadores
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Jugadores']"))).Click();

            // Esperar a que existan jugadores
            var primerJugador = espera.Until(d =>
            {
                var elementos = d.FindElements(By.CssSelector(".team-item"));
                return elementos.Count > 0 ? elementos[0] : null;
            });

            // Guardar el nombre del jugador
            string nombreJugador = primerJugador.FindElement(
                By.TagName("strong")).Text;

            // Hacer clic en Eliminar
            primerJugador.FindElement(
                By.XPath(".//button[contains(., 'Eliminar')]")).Click();

            // Aceptar confirmación de eliminación
            IAlert confirmacion = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            confirmacion.Accept();

            // Esperar y aceptar el mensaje de éxito
            IAlert alertaExito = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            string mensaje = alertaExito.Text;
            alertaExito.Accept();

            // Verificar que el jugador ya no aparece
            espera.Until(d => !d.PageSource.Contains(nombreJugador));

            Assert.That(driver.PageSource, Does.Not.Contain(nombreJugador));

            TestContext.WriteLine("Jugador eliminado correctamente.");
            TestContext.WriteLine("Jugador: " + nombreJugador);
            TestContext.WriteLine("Mensaje: " + mensaje);
        }

     
[Test]
public void RegistrarActividad()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de actividades
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Actividades']"))).Click();

            // Abrir formulario
            espera.Until(d => d.FindElement(
                By.XPath("//button[contains(., 'Nueva actividad')]"))).Click();

            string nombre = "Actividad QA " + DateTime.Now.ToString("yyyyMMddHHmmss");
            string fecha = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd'T'HH:mm");
            string lugar = "Cancha de prueba QA";
            string descripcion = "Actividad registrada mediante Selenium.";

            // Completar los campos
            driver.FindElement(By.XPath(
                "//label[normalize-space()='Nombre']/following-sibling::input"))
                .SendKeys(nombre);

            var campoFecha = driver.FindElement(By.XPath(
     "//label[normalize-space()='Fecha']/following-sibling::input"));

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].value = arguments[1];" +
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));" +
                "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
                campoFecha, fecha);

            driver.FindElement(By.XPath(
                "//label[normalize-space()='Lugar']/following-sibling::input"))
                .SendKeys(lugar);

            driver.FindElement(By.XPath(
                "//label[normalize-space()='Descripción']/following-sibling::textarea"))
                .SendKeys(descripcion);

            // Guardar actividad
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Guardar actividad']")).Click();

            // Verificar el resultado del registro
            try
            {
                espera.Until(d =>
                {
                    try
                    {
                        d.SwitchTo().Alert();
                        return true;
                    }
                    catch (NoAlertPresentException)
                    {
                        return false;
                    }
                });

                var alerta = driver.SwitchTo().Alert();
                string mensaje = alerta.Text;
                alerta.Accept();

                Assert.Fail("La aplicación mostró una alerta: " + mensaje);
            }
            catch (WebDriverTimeoutException)
            {
                espera.Until(d => d.PageSource.Contains(nombre));

                Assert.That(driver.PageSource, Does.Contain(nombre));
                Assert.That(driver.PageSource, Does.Contain(lugar));

                TestContext.WriteLine("Actividad registrada correctamente: " + nombre);
            }
        }


        [Test]
        public void ConsultarActividades()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // Entrar al módulo de actividades
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Actividades']"))).Click();

            // Esperar a que cargue la lista o aparezca el mensaje vacío
            bool contenidoCargado = espera.Until(d =>
            {
                bool hayActividades = d.FindElements(
                    By.CssSelector(".activity-card")).Count > 0;

                bool listaVacia = d.FindElements(
                    By.CssSelector(".empty-state")).Count > 0;

                return hayActividades || listaVacia;
            });

            Assert.That(contenidoCargado, Is.True);

            // Comprobar los resultados encontrados
            var actividades = driver.FindElements(
                By.CssSelector(".activity-card"));

            if (actividades.Count > 0)
            {
                foreach (var actividad in actividades)
                {
                    Assert.That(
                        actividad.FindElement(By.TagName("h3")).Text,
                        Is.Not.Empty
                    );
                }

                TestContext.WriteLine(
                    "Consulta realizada correctamente. Total: " + actividades.Count
                );
            }
            else
            {
                Assert.That(
                    driver.PageSource,
                    Does.Contain("No hay actividades registradas")
                );

                TestContext.WriteLine(
                    "Consulta realizada correctamente. No hay actividades registradas."
                );
            }
        }




[Test]
public void EditarActividad()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // Entrar al módulo de actividades
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Actividades']"))).Click();

            // Abrir formulario
            espera.Until(d => d.FindElement(
                By.XPath("//button[contains(., 'Nueva actividad')]"))).Click();

            // Datos de prueba
            string nombreOriginal = "Actividad Edit QA " +
                DateTime.Now.ToString("yyyyMMddHHmmss");

            string fecha = DateTime.Now.AddDays(7).ToString("yyyy-MM-ddTHH:mm");
            string lugar = "Cancha QA";
            string descripcion = "Actividad para prueba de edición.";

            // Completar formulario
            driver.FindElement(By.XPath(
                "//label[normalize-space()='Nombre']/following-sibling::input"))
                .SendKeys(nombreOriginal);
            var campoFecha = driver.FindElement(
                By.CssSelector("input[type='datetime-local']"));

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "const setter = Object.getOwnPropertyDescriptor(" +
                "window.HTMLInputElement.prototype, 'value').set;" +
                "setter.call(arguments[0], arguments[1]);" +
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
                campoFecha, fecha);
            Assert.That(
    campoFecha.GetAttribute("value"),
    Is.EqualTo(fecha),
    "La fecha no se introdujo correctamente."
);

            driver.FindElement(By.XPath(
                "//label[normalize-space()='Lugar']/following-sibling::input"))
                .SendKeys(lugar);

            driver.FindElement(By.XPath(
                "//label[normalize-space()='Descripción']/following-sibling::textarea"))
                .SendKeys(descripcion);

            // Guardar actividad
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Guardar actividad']")).Click();

            // Esperar a que aparezca la actividad creada
            espera.Until(d => d.FindElements(
                By.CssSelector(".activity-card"))
                .Any(card => card.Text.Contains(nombreOriginal)));

            // Localizar nuestra actividad
            var actividad = driver.FindElements(
                By.CssSelector(".activity-card"))
                .First(card => card.Text.Contains(nombreOriginal));

            // Seleccionar Editar
            actividad.FindElement(
                By.XPath(".//button[contains(., 'Editar')]")).Click();

            // Modificar nombre
            var campoNombre = espera.Until(d => d.FindElement(
                By.XPath("//label[normalize-space()='Nombre']/following-sibling::input")));

            string nombreNuevo = nombreOriginal + " Modificada";

            campoNombre.Clear();
            campoNombre.SendKeys(nombreNuevo);

            // Guardar cambios
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Guardar cambios']")).Click();

            // Verificar actualización
            espera.Until(d => d.FindElements(
                By.CssSelector(".activity-card"))
                .Any(card => card.Text.Contains(nombreNuevo)));

            Assert.That(driver.PageSource, Does.Contain(nombreNuevo));

            TestContext.WriteLine("Actividad editada correctamente.");
            TestContext.WriteLine("Nuevo nombre: " + nombreNuevo);
        }

      
[Test]
public void EliminarActividad()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de actividades
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Actividades']"))).Click();

            // Esperar a que aparezcan las actividades
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card")).Count > 0);

            // Obtener la cantidad inicial de actividades
            int cantidadAntes = driver.FindElements(
                By.CssSelector(".activity-card")).Count;

            // Seleccionar la primera actividad
            var actividad = driver.FindElements(
                By.CssSelector(".activity-card"))[0];

            string nombreActividad = actividad.FindElement(
                By.TagName("h3")).Text;

            // Hacer clic en Eliminar
            actividad.FindElement(
                By.XPath(".//button[contains(., 'Eliminar')]")).Click();

            // Aceptar confirmación
            IAlert confirmacion = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            confirmacion.Accept();

            // Esperar a que React actualice la lista
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card")).Count
                < cantidadAntes);

            TestContext.WriteLine("Actividad eliminada correctamente.");
            TestContext.WriteLine("Actividad: " + nombreActividad);

            Assert.That(
                driver.FindElements(By.CssSelector(".activity-card")).Count,
                Is.LessThan(cantidadAntes));
        }


        [Test]
        public void RegistrarResultado()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Resultados']"))).Click();

            espera.Until(d => d.FindElement(
                By.XPath("//button[contains(., 'Nuevo resultado')]"))).Click();

            string equipoLocal = "Tigres QA " + DateTime.Now.ToString("HHmmss");
            string equipoVisitante = "Leones QA";
            string fecha = DateTime.Now.AddDays(7).ToString("yyyy-MM-ddTHH:mm");
            string lugar = "Cancha QA";

            // Equipo local
            var local = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. Tigres']"));
            local.SendKeys(equipoLocal);

            // Equipo visitante
            var visitante = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. Leones']"));
            visitante.SendKeys(equipoVisitante);

            // Carreras
            var carreras = driver.FindElements(
                By.CssSelector("input[type='number']"));

            carreras[0].SendKeys("5");
            carreras[1].SendKeys("3");

            // Fecha: actualizar el valor y notificar a React
            var campoFecha = driver.FindElement(
    By.CssSelector("input[type='datetime-local']"));

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "const setter = Object.getOwnPropertyDescriptor(" +
                "window.HTMLInputElement.prototype, 'value').set;" +
                "setter.call(arguments[0], arguments[1]);" +
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
                campoFecha, fecha);

            // Lugar
            var campoLugar = driver.FindElement(
                By.CssSelector("input[placeholder='Ej. Cancha ITLA']"));

            campoLugar.SendKeys(lugar);

            // Comprobar que los campos tengan valores
            Assert.That(local.GetAttribute("value"), Is.EqualTo(equipoLocal));
            Assert.That(visitante.GetAttribute("value"), Is.EqualTo(equipoVisitante));
            Assert.That(campoFecha.GetAttribute("value"), Is.EqualTo(fecha));
            Assert.That(campoLugar.GetAttribute("value"), Is.EqualTo(lugar));

            // Guardar
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Guardar resultado']")).Click();

            // Esperar el resultado registrado
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card"))
                 .Any(card => card.Text.Contains(equipoLocal)));

            Assert.That(driver.PageSource, Does.Contain(equipoLocal));
            Assert.That(driver.PageSource, Does.Contain(equipoVisitante));

            TestContext.WriteLine("Resultado registrado correctamente.");
            TestContext.WriteLine(equipoLocal + " 5 - 3 " + equipoVisitante);
        }

        
[Test]
public void ConsultarResultados()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de resultados
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Resultados']"))).Click();

            // Esperar a que aparezcan los resultados
            var resultados = espera.Until(d =>
            {
                var elementos = d.FindElements(By.CssSelector(".activity-card"));
                return elementos.Count > 0 ? elementos : null;
            });

            // Verificar que existen resultados
            Assert.That(resultados.Count, Is.GreaterThan(0));

            // Verificar que cada resultado tenga información visible
            foreach (var resultado in resultados)
            {
                Assert.That(
                    resultado.FindElement(By.TagName("h3")).Text,
                    Is.Not.Empty
                );
            }

            TestContext.WriteLine(
                "Consulta realizada correctamente. Total de resultados: "
                + resultados.Count
            );
        }

       
[Test]
public void EditarResultado()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de resultados
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Resultados']"))).Click();

            // Esperar resultados registrados
            var resultado = espera.Until(d =>
            {
                var elementos = d.FindElements(By.CssSelector(".activity-card"));
                return elementos.Count > 0 ? elementos[0] : null;
            });

            // Editar el primer resultado
            resultado.FindElement(
                By.XPath(".//button[contains(., 'Editar')]")).Click();

            // Modificar equipo local
            var campoLocal = espera.Until(d =>
                d.FindElement(By.CssSelector("input[placeholder='Ej. Tigres']")));

            string nuevoNombre = "Tigres Editado QA " + DateTime.Now.ToString("HHmmss");

            campoLocal.Clear();
            campoLocal.SendKeys(nuevoNombre);

            // Guardar cambios
            driver.FindElement(By.XPath(
                "//button[normalize-space()='Actualizar resultado']")).Click();

            // Esperar actualización
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card"))
                 .Any(card => card.Text.Contains(nuevoNombre)));

            Assert.That(driver.PageSource, Does.Contain(nuevoNombre));

            TestContext.WriteLine("Resultado actualizado correctamente.");
            TestContext.WriteLine("Nuevo equipo local: " + nuevoNombre);
        }


[Test]
public void EliminarResultado()
        {
            driver.Navigate().GoToUrl("http://localhost:60483/");

            WebDriverWait espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Entrar al módulo de resultados
            espera.Until(d => d.FindElement(
                By.XPath("//*[normalize-space()='Resultados']"))).Click();

            // Esperar a que existan resultados
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card")).Count > 0);

            // Obtener la cantidad inicial
            int cantidadAntes = driver.FindElements(
                By.CssSelector(".activity-card")).Count;

            // Seleccionar el primer resultado
            var resultado = driver.FindElements(
                By.CssSelector(".activity-card"))[0];

            string equipos = resultado.FindElement(By.TagName("h3")).Text;

            // Hacer clic en Eliminar
            resultado.FindElement(
                By.XPath(".//button[contains(., 'Eliminar')]")).Click();

            // Aceptar confirmación
            IAlert confirmacion = espera.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            confirmacion.Accept();

            // Esperar a que disminuya la cantidad de resultados
            espera.Until(d =>
                d.FindElements(By.CssSelector(".activity-card")).Count
                < cantidadAntes);

            int cantidadDespues = driver.FindElements(
                By.CssSelector(".activity-card")).Count;

            Assert.That(cantidadDespues, Is.LessThan(cantidadAntes));

            TestContext.WriteLine("Resultado eliminado correctamente.");
            TestContext.WriteLine("Resultado: " + equipos);
        }


        // ==========================================
        // CIERRE Y CAPTURA DE PANTALLA
        // ==========================================

        [TearDown]
        public void CerrarNavegador()
        {
            if (driver != null)
            {
                try
                {
                    string carpeta = Path.Combine(
                        TestContext.CurrentContext.WorkDirectory,
                        "Capturas"
                    );

                    Directory.CreateDirectory(carpeta);

                    string nombrePrueba =
                        TestContext.CurrentContext.Test.Name;

                    foreach (char caracter in Path.GetInvalidFileNameChars())
                    {
                        nombrePrueba = nombrePrueba.Replace(
                            caracter,
                            '_'
                        );
                    }

                    string archivo = Path.Combine(
                        carpeta,
                        nombrePrueba + ".png"
                    );

                    ((ITakesScreenshot)driver)
                        .GetScreenshot()
                        .SaveAsFile(archivo);
                }
                finally
                {
                    driver.Quit();
                    driver.Dispose();
                    driver = null;
                }
            }
        }
    }
}
