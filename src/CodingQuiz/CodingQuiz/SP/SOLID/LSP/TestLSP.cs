namespace CodingQuiz.SP.SOLID.LSP
{
	[EntryClass("LSP")]
	internal class TestLSP
	{
		[EntryMethod]
		public static void LSPEntry()
		{
			System.Console.WriteLine("Liskov Substitution Principle: Fruit");
			Sample1.Without_Lsp.Without_Lsp.LSPMain();

			Sample1.With_Lsp.With_Lsp.LSPMain();

			System.Console.WriteLine("=========================");

			System.Console.WriteLine("Liskov Substitution Principle: File Reader/Writer");
			Sample2.Without_Lsp.Without_Lsp.LSPMain();

			Sample2.With_Lsp.With_Lsp.LSPMain();

			System.Console.WriteLine("=========================");
		}
	}
}
