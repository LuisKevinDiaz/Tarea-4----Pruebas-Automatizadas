using NUnit.Framework;
using OpenQA.Selenium;

namespace PruebasSeleniumEquipos.Tests;

public class Hu03BuscarTests : BaseTest
{
    [Test]
    public void Hu03_Buscar_CaminoFeliz()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("input-buscar")).SendKeys("Router");

        var filas = Driver.FindElements(By.CssSelector(".fila-equipo"));
        Assert.That(filas.Count, Is.EqualTo(1));
        Assert.That(filas[0].Text, Does.Contain("Router Cisco 2900"));
    }

    [Test]
    public void Hu03_Buscar_Negativo_SinResultados()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("input-buscar")).SendKeys("ImpresoraFantasma");

        string mensaje = Driver.FindElement(By.Id("mensaje-vacio")).Text;
        Assert.That(mensaje, Is.EqualTo("No se encontraron equipos."));
    }

    [Test]
    public void Hu03_Buscar_Limites_UnCaracter()
    {
        IniciarSesion();

        Driver.FindElement(By.Id("input-buscar")).SendKeys("D");

        var filas = Driver.FindElements(By.CssSelector(".fila-equipo"));
        string tabla = Driver.FindElement(By.Id("tabla-body")).Text;
        Assert.That(filas.Count, Is.GreaterThanOrEqualTo(1));
        Assert.That(tabla, Does.Contain("Laptop Dell Latitude"));
    }
}