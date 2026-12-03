using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;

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

            driver = new ChromeDriver(options);
        }

        [Test]
        public void VerificarPaginaPrincipal()
        {
            // Abrir la aplicación
            driver.Navigate().GoToUrl("http://localhost:60483/");

            // Obtener el contenido de la página
            string contenido = driver.FindElement(By.TagName("body")).Text;

            // Verificar que cargó el sistema
            Assert.That(contenido, Does.Contain("Manager Activities"));

            // Verificar las opciones principales
            Assert.That(contenido, Does.Contain("Equipos"));
            Assert.That(contenido, Does.Contain("Jugadores"));
            Assert.That(contenido, Does.Contain("Actividades"));
            Assert.That(contenido, Does.Contain("Resultados"));
        }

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

                    string archivo = Path.Combine(
                        carpeta,
                        TestContext.CurrentContext.Test.Name + ".png"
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