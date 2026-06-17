using Learn.Application.DTOS.EmailDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.IService
{
    public interface IEmailService
    {
        public void SendMail(Email email);
    }
}
