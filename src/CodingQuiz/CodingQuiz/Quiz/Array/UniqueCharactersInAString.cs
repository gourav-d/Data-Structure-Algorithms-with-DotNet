using System;
using System.Collections.Generic;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("UniqueCharactersInAString")]
	public class UniqueCharactersInAString
	{
		[EntryMethod]
		public static void Entry()
		{
			UniqueCharactersInAString obj = new UniqueCharactersInAString();
			obj.UniqueCharactersInAStringCheck("abcdea");
			obj.UniqueCharactersInAStringCheck("abcde");
		}

		public void UniqueCharactersInAStringCheck(string input)
		{
			//Solution :: 1 using dictionary

			Common.WriteToConsole($"Unique Characters In A String Input: {input}");

			Dictionary<char, int> dict = new Dictionary<char, int>();
			bool isUniqueStr = true;

			foreach (var ch in input)
			{
				if (!dict.ContainsKey(ch))
				{
					dict.Add(ch, 1);
				}
				else
				{
					Console.WriteLine($"Solution 1::String contain duplicate character { ch} ");
					isUniqueStr = false;
					break;
				}
			}

			if(isUniqueStr)
				Console.WriteLine("Solution 1::Input string is Unique");


			//Solution :: 2 using HashSet

			HashSet<char> hset = new HashSet<char>();

			foreach (var ch in input)
			{
				hset.Add(ch);
			}

			if (hset.Count != input.Length)
			{
				Console.WriteLine($"Solution 2::String contain duplicate character");
				return;
			}
			Console.WriteLine("Solution 2::Input string is Unique");
		}
	}
}
