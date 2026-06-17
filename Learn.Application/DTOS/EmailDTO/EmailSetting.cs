using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.DTOS.EmailDTO
{
    public class EmailSetting
    {
        private readonly IConfiguration _config;
        public EmailSetting(IConfiguration config)
        {
            _config = config;
            SendMail = Convert.ToBoolean(_config["MailSettings:SendMail"]);
            FromMailAddress = _config["MailSettings:FromMailAddress"];
            FromMailPassword = _config["MailSettings:FromMailPassword"];
            Port = _config["MailSettings:Port"];
            smtp = _config["MailSettings:smtp"];
        }



        public bool SendMail { get; set; }
        public string FromMailAddress { get; set; }
        public string FromMailPassword { get; set; }
        public string Port { get; set; }
        public string smtp { get; set; }
    }
}
