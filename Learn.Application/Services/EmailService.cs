using Learn.Application.DTOS.EmailDTO;
using Learn.Application.IService;
using Learn.Domain.IRepositories;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
         private readonly IUnitOfWork _UnitOfWork;

        public EmailService(IConfiguration config, IUnitOfWork unitOfWork)
        {
            _config = config;
            _UnitOfWork = unitOfWork;
        }

        public async void SendMail(Email email)
        {
            try
            {
                var _EmailSettings = new EmailSetting(_config);
                if (_EmailSettings.SendMail)
                {
                    string FromMailAddress = _EmailSettings.FromMailAddress;
                    string FromMailPassword = _EmailSettings.FromMailPassword;
                    string Smtp = _EmailSettings.smtp;
                    string port = _EmailSettings.Port;

                    MailMessage mail = new MailMessage(FromMailAddress, email.To);
                    SmtpClient client = new SmtpClient(Smtp, int.Parse(port));
                   // client.UseDefaultCredentials = true;

                    client.Port = Convert.ToInt32(port);
                    client.Credentials = new System.Net.NetworkCredential(FromMailAddress, FromMailPassword);
                    client.EnableSsl = false;

                    mail.Subject = email.Subject;
                    mail.Body = email.Body;

                    await client.SendMailAsync(mail);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);


            }

        }
    }
}