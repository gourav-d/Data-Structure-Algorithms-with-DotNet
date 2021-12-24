using System;

namespace CodingQuiz.DP.Cascade.Cascade
{
	public class CasecadeMailSample
    {
        private string _to;
        private string _from;
        private string _body;
        private string _subject;


        public CasecadeMailSample To(string to)
        {
            _to = to;
            Console.WriteLine($"To: {_to}");
            return this;
        }

        public CasecadeMailSample From(string from)
        {
            _from = from;
            Console.WriteLine($"From: {_from}");
            return this;
        }

        public CasecadeMailSample Subject(string subject)
        {
            _subject = subject;
            Console.WriteLine($"Subject: {_subject}");
            return this;
        }

        public CasecadeMailSample Body(string body)
        {
            _body = body;
            Console.WriteLine($"Body: {_body}");
            return this;
        }

        public void Send()
        {
            Console.WriteLine("Mail sent.");
        }
    }
}
