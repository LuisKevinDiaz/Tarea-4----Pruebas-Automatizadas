using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PruebasSeleniumEquipos.Tests;

public class Hu02CrearTests : BaseTest
{
    [Test]
    public void Hu02_Crear_CaminoFeliz()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("equipo-nombre")).SendKeys("Switch Juniper QFX");
        new SelectElement(Driver.FindElement(By.Id("equipo-categoria"))).SelectByValue("Red");
        Driver.FindElement(By.Id("equipo-serial")).SendKeys("SN-5100");
        Driver.FindElement(By.Id("equipo-cantidad")).SendKeys("6");
        Driver.FindElement(By.Id("btn-guardar")).Click();

        string mensaje = Driver.FindElement(By.Id("form-exito")).Text;
        string tabla = Driver.FindElement(By.Id("tabla-body")).Text;
        Assert.That(mensaje, Is.EqualTo("Equipo registrado correctamente."));
        Assert.That(tabla, Does.Contain("Switch Juniper QFX"));
    }

    [Test]
    public void Hu02_Crear_Negativo_CamposVacios()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("btn-guardar")).Click();

        string error = Driver.FindElement(By.Id("form-error")).Text;
        Assert.That(error, Is.EqualTo("Completa todos los campos obligatorios."));
    }

    [Test]
    public void Hu02_Crear_Limites_CantidadFueraDeRango()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("equipo-nombre")).SendKeys("Firewall Fortigate");
        Driver.FindElement(By.Id("equipo-serial")).SendKeys("SN-9000");
        Driver.FindElement(By.Id("equipo-cantidad")).SendKeys("0");
        Driver.FindElement(By.Id("btn-guardar")).Click();

        string error = Driver.FindElement(By.Id("form-error")).Text;
        Assert.That(error, Is.EqualTo("La cantidad debe estar entre 1 y 999."));
    }
}