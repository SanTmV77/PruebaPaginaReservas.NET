using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using ReservasFodun.Application.Interfaces;
using ReservasFodun.Infrastructure.Data;

namespace ReservasFodun.Infrastructure.Email;

public class ServicioCorreoSmtp : ServicioCorreo
{
    private readonly ApplicationDbContext _context;

    public ServicioCorreoSmtp(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task EnviarCorreoAsync(string destinatario, string asunto, string contenidoHtml)
    {
        var remitente = await _context.Remitentes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Activo);

        if (remitente is null)
        {
            throw new InvalidOperationException("No existe un remitente activo configurado para enviar correos.");
        }

        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(remitente.Nombre, remitente.Email));
        mensaje.To.Add(MailboxAddress.Parse(destinatario));
        mensaje.Subject = asunto;
        mensaje.Body = new BodyBuilder
        {
            HtmlBody = contenidoHtml
        }.ToMessageBody();

        using var cliente = new SmtpClient();
        var seguridad = remitente.UsarSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;

        await cliente.ConnectAsync(remitente.ServidorSmtp, remitente.Puerto, seguridad);
        await cliente.AuthenticateAsync(remitente.UsuarioSmtp, remitente.ClaveSmtp);
        await cliente.SendAsync(mensaje);
        await cliente.DisconnectAsync(true);
    }
}
