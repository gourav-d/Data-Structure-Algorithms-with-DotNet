using CodingQuiz.DP.Cascade.Cascade;
using CodingQuiz.DP.Cascade.CasecadeIWithLamda;
using System;

namespace CodingQuiz.DP.Cascade
{
	[EntryClass("Cascade")]
	class TestCasecade
	{
		[EntryMethod]
		public static void CasecadeEntry()
		{
			//Client Code using Cascade design pattern
			new CasecadeMailSample()
				.To("customer@amazon.com")
				.From("noreply@amazon.com")
				.Subject("Enquiry Resolved")
				.Body("MAil BODY")
				.Send();

			//Client Code using Lambda Cascade design pattern
			CasecadeLambdaMailSample.Send((m) => m.To("customer@amazon.com")
							.From("noreply@amazon.com")
							.Subject("Enquiry Resolved")
							.Body("MAil BODY")
							);

			Console.WriteLine("Hello World!");
		}
	}
}
