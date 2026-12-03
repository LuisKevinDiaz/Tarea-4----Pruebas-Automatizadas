using System.Net;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PruebasSeleniumEquipos.Tests;

[SetUpFixture]
public class TestSetup
{
    public const string BaseUrl = "http://localhost:8085/";
    public static IWebDriver Driver { get; private set; } = null!;
    public static string RootDir { get; private set; } = null!;

    private HttpListener? _servidor;
    private Thread? _hiloServidor;

    [OneTimeSetUp]
    public void IniciarEntorno()
    {
        RootDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        string carpetaApp = Path.Combine(RootDir, "app");

        _servidor = new HttpListener();
        _servidor.Prefixes.Add(BaseUrl);
        _servidor.Start();

        _hiloServidor = new Thread(() => ServirArchivos(carpetaApp)) { IsBackground = true };
        _hiloServidor.Start();

        var opciones = new ChromeOptions();
        opciones.AddArgument("--window-size=1280,850");
        Driver = new ChromeDriver(opciones);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
    }

    private void ServirArchivos(string carpetaApp)
    {
        while (_servidor != null && _servidor.IsListening)
        {
            try
            {
                var ctx = _servidor.GetContext();
                string rutaRelativa = ctx.Request.Url?.AbsolutePath.TrimStart('/') ?? "";
                if (string.IsNullOrEmpty(rutaRelativa))
                    rutaRelativa = "index.html";

                string rutaCompleta = Path.Combine(carpetaApp, rutaRelativa);
                if (File.Exists(rutaCompleta))
                {
                    byte[] contenido = File.ReadAllBytes(rutaCompleta);
                    ctx.Response.ContentType = Path.GetExtension(rutaCompleta) switch
                    {
                        ".html" => "text/html; charset=utf-8",
                        ".css" => "text/css; charset=utf-8",
                        ".js" => "application/javascript; charset=utf-8",
                        _ => "application/octet-stream"
                    };
                    ctx.Response.ContentLength64 = contenido.Length;
                    ctx.Response.OutputStream.Write(contenido, 0, contenido.Length);
                }
                else
                {
                    ctx.Response.StatusCode = 404;
                }
                ctx.Response.OutputStream.Close();
            }
            catch
            {
                break;
            }
        }
    }

    [OneTimeTearDown]
    public void CerrarEntorno()
    {
        Driver?.Quit();
        Driver?.Dispose();

        _servidor?.Stop();
        _servidor?.Close();

        string rutaReporte = Path.Combine(RootDir, "reporte.html");
        ReporteHtml.Generar(rutaReporte);
    }
}