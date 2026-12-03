using NUnit.Framework;
using OpenQA.Selenium;

namespace PruebasSeleniumEquipos.Tests;

public class Hu05EliminarTests : BaseTest
{
    [Test]
    public void Hu05_Eliminar_CaminoFeliz()
    {
        IniciarSesion();

        Driver.FindElement(By.CssSelector(".btn-eliminar")).Click();
        Driver.FindElement(By.Id("btn-confirmar-eliminar")).Click();

        var filas = Driver.FindElements(By.CssSelector(".fila-equipo"));
        Assert.That(filas.Count, Is.EqualTo(1));
    }

    [Test]
    public void Hu05_Eliminar_Negativo_CancelarModal()
    {
        IniciarSesion();

        Driver.FindElement(By.CssSelector(".btn-eliminar")).Click();
        Driver.FindElement(By.Id("btn-cancelar-eliminar")).Click();

        var filas = Driver.FindElements(By.CssSelector(".fila-equipo"));
        Assert.That(filas.Count, Is.EqualTo(2));
    }

    [Test]
    public void Hu05_Eliminar_Limites_VaciarTabla()
    {
        IniciarSesion();

        for (int i = 0; i < 2; i++)
        {
            Driver.FindElement(By.CssSelector(".btn-eliminar")).Click();
            Driver.FindElement(By.Id("btn-confirmar-eliminar")).Click();
        }

        string mensaje = Driver.FindElement(By.Id("mensaje-vacio")).Text;
        string contador = Driver.FindElement(By.Id("contador-equipos")).Text;
        Assert.That(mensaje, Is.EqualTo("No hay equipos registrados."));
        Assert.That(contador, Is.EqualTo("0"));
    }
}