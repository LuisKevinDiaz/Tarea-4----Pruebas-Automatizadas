using NUnit.Framework;
using OpenQA.Selenium;

namespace PruebasSeleniumEquipos.Tests;

public class Hu01LoginTests : BaseTest
{
    [Test]
    public void Hu01_Login_CaminoFeliz()
    {
        Driver.FindElement(By.Id("login-usuario")).SendKeys("admin");
        Driver.FindElement(By.Id("login-clave")).SendKeys("1234");
        Driver.FindElement(By.Id("btn-login")).Click();

        string usuario = Driver.FindElement(By.Id("usuario-activo")).Text;
        Assert.That(usuario, Does.Contain("admin"));
    }

    [Test]
    public void Hu01_Login_Negativo_ClaveIncorrecta()
    {
        Driver.FindElement(By.Id("login-usuario")).SendKeys("admin");
        Driver.FindElement(By.Id("login-clave")).SendKeys("9999");
        Driver.FindElement(By.Id("btn-login")).Click();

        string error = Driver.FindElement(By.Id("login-error")).Text;
        Assert.That(error, Is.EqualTo("Usuario o clave incorrectos."));
    }

    [Test]
    public void Hu01_Login_Limites_LongitudMinima()
    {
        Driver.FindElement(By.Id("login-usuario")).SendKeys("abc");
        Driver.FindElement(By.Id("login-clave")).SendKeys("123");
        Driver.FindElement(By.Id("btn-login")).Click();

        string error = Driver.FindElement(By.Id("login-error")).Text;
        Assert.That(error, Does.Contain("entre 4 y 20 caracteres"));
    }
}