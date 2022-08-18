using System;
using System.Text;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("SentenceReversal")]
	public class SentenceReversal
	{
		[EntryMethod]
		public static void Entry()
		{
			SentenceReversal sentenceReversal = new SentenceReversal();
			var output = sentenceReversal.ReverseSentence(" abc def ");
			Console.WriteLine("Output: " + output);

			output = sentenceReversal.ReverseSentence("Hello John     how are you   ");
			Console.WriteLine("Output: " + output);

			output = sentenceReversal.ReverseSentence("      space before");
			Console.WriteLine("Output: " + output);
		}

		public string ReverseSentence(string input)
		{
			Common.WriteToConsole($"Reverse Sentence Input: {input}");
			StringBuilder output = new StringBuilder();

			if (string.IsNullOrEmpty(input))
			{
				return string.Empty;
			}


			string[] strArray = input.Split(' ');

			int counter = strArray.Length - 1;


			while (counter >= 0)
			{
				if(strArray[counter] != "")
				output.Append($"{strArray[counter]} ");
				counter--;
			}

			return output.ToString();
		}
	}
}
