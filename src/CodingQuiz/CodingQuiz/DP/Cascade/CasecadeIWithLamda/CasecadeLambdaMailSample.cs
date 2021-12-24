using System;

namespace CodingQuiz.DP.Cascade.CasecadeIWithLamda
{
	class CasecadeLambdaMailSample
	{
        private string _to;
        private string _from;
        private string _body;
        private string _subject;


        public CasecadeLambdaMailSample To(string to)
        {
            _to = to;
            Console.WriteLine($"To: {_to}");
            return this;
        }

        public CasecadeLambdaMailSample From(string from)
        {
            _from = from;
            Console.WriteLine($"From: {_from}");
            return this;
        }

        public CasecadeLambdaMailSample Subject(string subject)
        {
            _subject = subject;
            Console.WriteLine($"Subject: {_subject}");
            return this;
        }

        public CasecadeLambdaMailSample Body(string body)
        {
            _body = body;
            Console.WriteLine($"Body: {_body}");
            return this;
        }

        public static void Send(Action<CasecadeLambdaMailSample> action)
        {
            action(new CasecadeLambdaMailSample());
            Console.WriteLine("Mail sent.");
        }
    }
}
