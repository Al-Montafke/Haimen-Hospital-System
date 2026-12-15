using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using HaimenHospital.Core.Data;

namespace HaimenHospital.Tests
{
    public class FakeMailSender : IMailSender
    {
        public List<(string To, string Subject, string Body)> Sent { get; } = new();

        public void Send(string to, string subject, string body) => Sent.Add((to, subject, body));

        // A regex expression that only takes exactly six digits and nothing else.
        public string LastCode() => Regex.Match(Sent[^1].Body, @"\b\d{6}\b").Value;
    }
}
