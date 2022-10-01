using System;

namespace CodingQuiz.Utility
{
	public static class Common
	{
		public static void WriteToConsole(string message)
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine(message);
			Console.ForegroundColor = ConsoleColor.White;
		}

		public static void WriteToConsole(int[] data)
		{
			Console.ForegroundColor = ConsoleColor.Green;
			foreach (var item in data)
			{
				Console.Write(item + " ");
			}
			Console.ForegroundColor = ConsoleColor.White;
		}

	}
}
