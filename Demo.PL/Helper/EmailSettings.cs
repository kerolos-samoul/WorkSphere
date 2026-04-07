using Demo.DAL.Models;
using Demo.PL.Settings;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;
//using System.Net.Mail;

namespace Demo.PL.Helper
{
    public class EmailSettings : IMailService
    {
        private MailSettings _options;

        public EmailSettings(IOptions<MailSettings> options) 
        {
            _options=options.Value;
        }
        ///public static void SendEmail(Email email)
        ///{
        ///	// Mail server : gmail
        ///	var client = new SmtpClient("smtp.gmail.com", 587);
        ///	client.EnableSsl = true;
        ///	client.Credentials = new NetworkCredential("REMOVED_MAIL", "REMOVED_MAIL_PASSWORD");
        ///	client.Send("REMOVED_MAIL", email.Recipients, email.Subject, email.Body);
        ///}
        public void SendMail(Email email)
        {
            var mail = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_options.Email),
                Subject = email.Subject,

            };

            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.From.Add(new MailboxAddress(_options.DisplayName,_options.Email));

            var builder=new BodyBuilder();
            builder.TextBody=email.Body;

            mail.Body=builder.ToMessageBody();

            using var smtp = new SmtpClient();

            smtp.Connect(_options.Host, _options.Port,MailKit.Security.SecureSocketOptions.StartTls);

            smtp.Authenticate(_options.Email, _options.Password);

            smtp.Send(mail);

            smtp.Disconnect(true);
           
        }
    }
}
