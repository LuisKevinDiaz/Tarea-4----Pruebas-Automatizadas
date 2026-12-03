using System.Net;
using System.Text;

namespace PruebasSeleniumEquipos.Tests;

public record ResultadoPrueba(
    string Nombre,
    bool Paso,
    string Mensaje,
    string CapturaBase64,
    string ArchivoCaptura,
    string Hora
);

public static class ReporteHtml
{
    private static readonly List<ResultadoPrueba> Resultados = new();

    public static void Agregar(ResultadoPrueba resultado)
    {
        Resultados.Add(resultado);
    }

    public static void Generar(string rutaSalida)
    {
        int total = Resultados.Count;
        int pasaron = Resultados.Count(r => r.Paso);
        int fallaron = total - pasaron;

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang='es'><head><meta charset='UTF-8'>");
        sb.AppendLine("<title>Reporte de Pruebas Automatizadas - Selenium C#</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{font-family:Arial,sans-serif;background:#f4f6f8;margin:0;padding:24px;color:#1f2937}");
        sb.AppendLine(".contenedor{max-width:1100px;margin:0 auto;background:#fff;padding:24px;border-radius:8px;box-shadow:0 2px 8px rgba(0,0,0,.08)}");
        sb.AppendLine(".resumen{display:flex;gap:14px;margin:16px 0 24px}");
        sb.AppendLine(".caja{padding:12px 18px;border-radius:6px;background:#eef2ff;font-weight:bold}");
        sb.AppendLine(".ok{background:#dcfce7;color:#166534}.fail{background:#fee2e2;color:#991b1b}");
        sb.AppendLine("table{width:100%;border-collapse:collapse}th,td{border:1px solid #e2e8f0;padding:10px;text-align:left;vertical-align:top;font-size:14px}");
        sb.AppendLine("th{background:#1e293b;color:#fff}.badge{padding:3px 8px;border-radius:4px;font-weight:bold;font-size:12px}");
        sb.AppendLine("img{max-width:420px;border:1px solid #cbd5e1;border-radius:4px;margin-top:8px}");
        sb.AppendLine("</style></head><body><div class='contenedor'>");
        sb.AppendLine("<h1>Reporte de Pruebas Automatizadas (Selenium + C#)</h1>");
        sb.AppendLine($"<p>Fecha de ejecución: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
        sb.AppendLine("<div class='resumen'>");
        sb.AppendLine($"<div class='caja'>Total: {total}</div>");
        sb.AppendLine($"<div class='caja ok'>Pasaron: {pasaron}</div>");
        sb.AppendLine($"<div class='caja fail'>Fallaron: {fallaron}</div>");
        sb.AppendLine("</div><table><thead><tr><th>Prueba</th><th>Estado</th><th>Hora</th><th>Evidencia</th></tr></thead><tbody>");

        foreach (var r in Resultados)
        {
            string clase = r.Paso ? "ok" : "fail";
            string textoEstado = r.Paso ? "PASSED" : "FAILED";
            string detalleError = string.IsNullOrWhiteSpace(r.Mensaje)
                ? ""
                : $"<p style='color:#991b1b;margin:6px 0'>{WebUtility.HtmlEncode(r.Mensaje)}</p>";

            sb.AppendLine("<tr>");
            sb.AppendLine($"<td><strong>{WebUtility.HtmlEncode(r.Nombre)}</strong>{detalleError}</td>");
            sb.AppendLine($"<td><span class='badge {clase}'>{textoEstado}</span></td>");
            sb.AppendLine($"<td>{r.Hora}</td>");
            sb.AppendLine($"<td><details><summary>Ver captura ({WebUtility.HtmlEncode(r.ArchivoCaptura)})</summary>");
            sb.AppendLine($"<img src='data:image/png;base64,{r.CapturaBase64}' alt='{WebUtility.HtmlEncode(r.Nombre)}'/></details></td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</tbody></table></div></body></html>");
        File.WriteAllText(rutaSalida, sb.ToString(), Encoding.UTF8);
    }
}