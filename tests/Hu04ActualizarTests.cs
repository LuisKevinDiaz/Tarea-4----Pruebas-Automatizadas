using NUnit.Framework;
using OpenQA.Selenium;

namespace PruebasSeleniumEquipos.Tests;

public class Hu04ActualizarTests : BaseTest
{
    [Test]
    public void Hu04_Actualizar_CaminoFeliz()
    {
        IniciarSesion();

        Driver.FindElement(By.CssSelector(".btn-editar")).Click();

        var campoNombre = Driver.FindElement(By.Id("equipo-nombre"));
        campoNombre.Clear();
        campoNombre.SendKeys("Router Cisco 2900 Pro");

        var campoCant = Driver.FindElement(By.Id("equipo-cantidad"));
        campoCant.Clear();
        campoCant.SendKeys("10");

        Driver.FindElement(By.Id("btn-guardar")).Click();

        string mensaje = Driver.FindElement(By.Id("form-exito")).Text;
        string tabla = Driver.FindElement(By.Id("tabla-body")).Text;
        Assert.That(mensaje, Is.EqualTo("Equipo actualizado correctamente."));
        Assert.That(tabla, Does.Contain("Router Cisco 2900 Pro"));
    }

    [Test]
    public void Hu04_Actualizar_Negativo_NombreVacio()
    {
        IniciarSesion();

        Driver.FindElement(By.CssSelector(".btn-editar")).Click();
        Driver.FindElement(By.Id("equipo-nombre")).Clear();
        Driver.FindElement(By.Id("btn-guardar")).Click();

        string error = Driver.FindElement(By.Id("form-error")).Text;
        Assert.That(error, Is.EqualTo("Completa todos los campos obligatorios."));
    }

    [Test]
    public void Hu04_Actualizar_Limites_CantidadMaxima()
    {
        IniciarSesion();

        Driver.FindElement(By.CssSelector(".btn-editar")).Click();

        var campoCant = Driver.FindElement(By.Id("equipo-cantidad"));
        campoCant.Clear();
        campoCant.SendKeys("1000");
        Driver.FindElement(By.Id("btn-guardar")).Click();

        string error = Driver.FindElement(By.Id("form-error")).Text;
        Assert.That(error, Is.EqualTo("La cantidad debe estar entre 1 y 999."));
    }
}