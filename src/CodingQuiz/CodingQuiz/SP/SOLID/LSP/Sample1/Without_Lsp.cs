using System;

namespace CodingQuiz.SP.SOLID.LSP.Sample1.Without_Lsp
{
	internal class Without_Lsp
	{
		public static void LSPMain()
		{
			Console.WriteLine("Not folling the LSP");
			Apple apple = new Apple();
			Console.WriteLine(apple.GetColor());

			Apple apple1 = new Orange();
			Console.WriteLine(apple1.GetColor());

		}
	}
	public class Apple
	{
		public virtual string GetColor()
		{
			return "Red";
		}
	}
	public class Orange : Apple
	{
		public override string GetColor()
		{
			return "Orange";
		}
	}
}
