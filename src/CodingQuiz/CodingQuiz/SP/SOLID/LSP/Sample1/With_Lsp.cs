using System;

namespace CodingQuiz.SP.SOLID.LSP.Sample1.With_Lsp
{
	internal class With_Lsp
	{
		public static void LSPMain()
		{
			Console.WriteLine("Folling the LSP");
			Fruit apple = new Apple();
			Console.WriteLine(apple.GetColor());

			Fruit orange = new Orange();
			Console.WriteLine(orange.GetColor());

		}
	}

	public abstract class Fruit
	{
		public abstract string GetColor();
	}

	public class Apple : Fruit
	{
		public override string GetColor()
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
