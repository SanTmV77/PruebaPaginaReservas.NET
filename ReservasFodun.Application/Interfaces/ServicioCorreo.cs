namespace ReservasFodun.Application.Interfaces;

public interface ServicioCorreo
{
    Task EnviarCorreoAsync(string destinatario, string asunto, string contenidoHtml);
}
