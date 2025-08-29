using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;


namespace Utitlity
{
    public class EmailSender : IEmailSender
    {

        public string SendGridSecret { get; set; }
        public string MaiTrapSetting { get; set; }


        public EmailSender(IConfiguration _config)
        {
            SendGridSecret = _config.GetValue<string>("SendGrid:SecretKey");

        }
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            
            using (var client = new SmtpClient("sandbox.smtp.mailtrap.io", 2525))
            {
                client.Credentials = new NetworkCredential("5cea5ff8180498", "58c9a0189e7e06");
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("adminaslti@gmail.com", "Alsti Furniture"),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
            }


        }
    }
}


//logic to send email

//var client = new SendGridClient(SendGridSecret);

//var from = new EmailAddress("adminaslti@gmail.com", "Alsti Furniture");
//var to = new EmailAddress(email);
//var message = MailHelper.CreateSingleEmail(from, to, subject, "", htmlMessage);
//var client = new SmtpClient("sandbox.smtp.mailtrap.io", 2525)
//{
//    Credentials = new NetworkCredential("5cea5ff8180498", "58c9a0189e7e06"),
//    EnableSsl = true
//};
//client.Send("from@example.com", "to@example.com", "Hello world", "testbody");
//System.Console.WriteLine("Sent");


//return client.SendEmailAsync(message); 
