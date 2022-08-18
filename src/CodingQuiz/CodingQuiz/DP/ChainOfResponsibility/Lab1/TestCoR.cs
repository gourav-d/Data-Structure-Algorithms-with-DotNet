using CodingQuiz.DP.ChainOfResponsibility.Lab1.Middleware;

namespace CodingQuiz.DP.ChainOfResponsibility.Lab1
{
	[EntryClass("ChainOfResponsibility")]
	internal class TestCoR
	{
		[EntryMethod]
		public static void Entry()
		{
			PipelineTest.Test();
			PipelineTest.TestV2();



			PipelineTest.AsyncPipelineBuilderTest().GetAwaiter().GetResult();
			PipelineTest.AsyncPipelineBuilderTestV2().GetAwaiter().GetResult();
		}
	}
}
