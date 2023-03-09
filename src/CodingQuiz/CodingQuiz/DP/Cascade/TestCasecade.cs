using CodingQuiz.DP.Cascade.Cascade;
using CodingQuiz.DP.Cascade.CascadeAdvance;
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

			Console.WriteLine("====================================");

			//Client Code using Lambda Cascade design pattern
			CasecadeLambdaMailSample.Send((m) => m.To("customer@amazon.com")
							.From("noreply@amazon.com")
							.Subject("Enquiry Resolved")
							.Body("MAil BODY")
							);

            Console.WriteLine("====================================");

            //Client code using Advance Cascade design pattern
            //With this code, we can restrict client to call the methods in sequence.
            FluentSQLConnection.CreateConnection(config => 
				{
					config.ConnectionName = "Dev Connection";
				})
				.ForServer("localhost")
				.AndDatabase("sqldb")
				.AsUser("admin")
				.WithPassword("P@ssword")
				.Connect();

            Console.WriteLine("====================================");
        }
	}
}
