using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.Quiz.Array
{
	public class StringReversal
	{
		public static void Entry()
		{
			StringReversal stringReversal = new StringReversal();

			var output = stringReversal.ReverseString("ABCDE");
			Console.WriteLine($"StringReversal output: {output}");

			output = stringReversal.ReverseString("ABCD");
			Console.WriteLine($"StringReversal output: {output}");

			output = stringReversal.ReverseString("ABCD");
			Console.WriteLine($"StringReversal output: {output}");
		}

		public string ReverseString(string input)
		{
			Common.WriteToConsole($"Reverse String Input: {input}");
			string output = string.Empty;

			if (string.IsNullOrEmpty(input))
			{
				return output;
			}

			input = input.Trim();
			char[] inputCharArr = input.ToCharArray();

			int first = 0;
			int last = inputCharArr.Length - 1;
			char temp;

			while (first < last)
			{
				temp = inputCharArr[first];
				inputCharArr[first] = inputCharArr[last];
				inputCharArr[last] = temp;
				first += 1;
				last -= 1;
			}

			return new string(inputCharArr);
		}
	}
}
