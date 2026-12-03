using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace PruebasSeleniumEquipos.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver => TestSetup.Driver;

    [SetUp]
    public void PrepararPagina()
    {
        Driver.Navigate().GoToUrl(TestSetup.BaseUrl);
        ((IJavaScriptExecutor)Driver).ExecuteScript("localStorage.clear();");
        Driver.Navigate().GoToUrl(TestSetup.BaseUrl);
    }

    protected void IniciarSesion()
    {
        Driver.FindElement(By.Id("login-usuario")).SendKeys("admin");
        Driver.FindElement(By.Id("login-clave")).SendKeys("1234");
        Driver.FindElement(By.Id("btn-login")).Click();
        Thread.Sleep(200);
    }

    [TearDown]
    public void GuardarCapturaYResultado()
    {
        Thread.Sleep(250);

        string nombrePrueba = TestContext.CurrentContext.Test.Name;
        string carpetaCapturas = Path.Combine(TestSetup.RootDir, "capturas");
        Directory.CreateDirectory(carpetaCapturas);

        string nombreArchivo = $"{nombrePrueba}.png";
        string rutaCaptura = Path.Combine(carpetaCapturas, nombreArchivo);

        Screenshot captura = ((ITakesScreenshot)Driver).GetScreenshot();
        captura.SaveAsFile(rutaCaptura);

        bool paso = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed;
        string mensaje = TestContext.CurrentContext.Result.Message ?? "";

        ReporteHtml.Agregar(new ResultadoPrueba(
            Nombre: nombrePrueba,
            Paso: paso,
            Mensaje: mensaje,
            CapturaBase64: captura.AsBase64EncodedString,
            ArchivoCaptura: nombreArchivo,
            Hora: DateTime.Now.ToString("HH:mm:ss")
        ));
    }
}