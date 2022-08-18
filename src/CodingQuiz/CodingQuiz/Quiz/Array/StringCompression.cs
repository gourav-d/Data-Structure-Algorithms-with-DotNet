using System;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("StringCompression")]
	public class StringCompression
	{
		[EntryMethod]
		public static void Entry()
		{
			StringCompression strCompression = new StringCompression();
			var out1 = strCompression.GetCompressedString("AAAABBBBCCCCCDDEEEE");
			Console.WriteLine("Output: " + out1);

			out1 = strCompression.GetCompressedString("AAB");
			Console.WriteLine("Output: " + out1);

			out1 = strCompression.GetCompressedString("AAAaaa");
			Console.WriteLine("Output: " + out1);
		}

		public string GetCompressedString(string input)
		{
			string output = string.Empty;

			if (string.IsNullOrEmpty(input))
				return output;

			char[] chInput = input.ToCharArray();

			int moveFwd = 1; // This is very important in logic
			char ch = chInput[0];
			int charCounter = 1;

			while (moveFwd < chInput.Length)
			{
				if (ch == chInput[moveFwd])
				{
					charCounter += 1;
				}
				else
				{
					output += $"{ch}{charCounter}";
					ch = chInput[moveFwd];
					charCounter = 1;
				}

				moveFwd++;
			}

			output += $"{ch}{charCounter}";








			return output;
		}
	}
}
