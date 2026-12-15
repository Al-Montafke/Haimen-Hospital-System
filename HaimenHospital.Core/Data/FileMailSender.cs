using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Data;

namespace HaimenHospital.Core.Data
{
    public class FileMailSender : IMailSender
    {
        private readonly string _folder;

        public FileMailSender(string? folder = null) =>
            _folder = folder ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Haimen Hospital", "Outbox");
        
        public void Send(string to, string subject, string body)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                var file = Path.Combine(_folder, $"{DateTime.Now:yyyy-MM-dd HH-mm-ss-fff}.txt");
                File.WriteAllText(file, $"To: {to}\nSubject: {subject}\n\n{body}\n");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException("The email couldn't be sent", ex);
            }
        }
    }
}
