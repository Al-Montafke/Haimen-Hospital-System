using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Data;

namespace HaimenHospital.Core.Data
{
    public interface IMailSender
    {
        void Send(string to, string subject, string body);
    }
}
