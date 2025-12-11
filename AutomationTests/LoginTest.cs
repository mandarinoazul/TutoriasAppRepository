using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;
using System;

namespace TutoriasApp.Tests
{
    public class LoginAutomation
    {
        IWebDriver driver;

        [Fact]
        public void ValidarLoginExitoso()
        {
            // 1. Configuración del Navegador
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            try
            {
                // 2. Navegación a la web del proyecto
                driver.Navigate().GoToUrl("http://localhost:5000/login");

                // 3. Localizar elementos (Simula lo que hace el usuario)
                var txtUsuario = driver.FindElement(By.Id("correo"));
                var txtPassword = driver.FindElement(By.Id("password"));
                var btnEntrar = driver.FindElement(By.Id("btn-login"));

                // 4. Interactuar con el formulario (Datos de prueba)
                txtUsuario.SendKeys("estudiante@itla.edu.do");
                txtPassword.SendKeys("Tutorias2024*");
                btnEntrar.Click();

                // 5. Validación (Assert) - Verificar que entramos al Dashboard
                System.Threading.Thread.Sleep(2000); // Espera de carga
                string urlActual = driver.Url;
                Assert.Contains("/dashboard", urlActual);
                
                Console.WriteLine("Prueba de Login: EXITOSA");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Prueba Fallida: " + ex.Message);
                throw;
            }
            finally
            {
                // 6. Cerrar navegador
                driver.Quit();
            }
        }
    }
}
