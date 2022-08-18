using System;
using System.Collections.Generic;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("Anagram")]
	public class Anagram
	{

		/// <summary>
		/// Another solution will be like, sort the char array and then start comparing
		/// </summary>
		[EntryMethod]
		public static void Entry()
		{
			Anagram anagram = new Anagram();

			anagram.AnagramCheck("And", "Dna"); //Anagram
			anagram.AnagramCheck("clint eastwood", "old west action"); //Anagram
			anagram.AnagramCheck("aa", "bb"); //Not an anagram
		}

		public void AnagramCheck(string str1, string str2)
		{
			Common.WriteToConsole($"Anagram Check Input: {str1} & {str2}");
			char[] ch1 = str1.ToLower().Replace(" ", "").ToCharArray();
			char[] ch2 = str2.ToLower().Replace(" ", "").ToCharArray();

			if (ch1.Length != ch2.Length)
			{
				Console.WriteLine("Strings are not an Anagram");
			}

			Dictionary<char, int> d1 = new Dictionary<char, int>();
			Dictionary<char, int> d2 = new Dictionary<char, int>();

			foreach (var ch in ch1)
			{
				if (!d1.ContainsKey(ch))
				{
					d1.Add(ch, 1);
				}
				else
				{
					d1[ch] = d1[ch] + 1;
				}
			}

			foreach (var ch in ch2)
			{
				if (!d2.ContainsKey(ch))
				{
					d2.Add(ch, 1);
				}
				else
				{
					d2[ch] = d2[ch] + 1;
				}
			}

			if (d1.Count != d2.Count)
			{
				Console.WriteLine("Strings are not an Anagram");
				return;
			}

			var isAnagram = true;

			foreach (var key in d1.Keys)
			{
				if (!d2.ContainsKey(key))
				{
					
					isAnagram = false;
					break;
				}

				if (d1[key] != d2[key])
				{
					isAnagram = false;
				}
			}

			if (isAnagram)
			{
				Console.WriteLine($"String1 is an Anagram of String2");
			}
			else
			{
				Console.WriteLine("Strings are not an Anagram");
			}
		}

		//public void AnagramCheckQuickSolution(string str1, string str2)
		//{
		//	Common.WriteToConsole($"Anagram Check Quick Solution Input: {str1} & {str2}");
		//	char[] ch1 = str1.ToLower().Replace(" ", "").ToCharArray();
		//	char[] ch2 = str2.ToLower().Replace(" ", "").ToCharArray();

		//	if (ch1.Length != ch2.Length)
		//	{
		//		Console.WriteLine("Strings are not an Anagram");
		//	}

		//	ch1.ToList().Sort();
		//	ch2.ToList().Sort();

		//	var inter

		//}
	}
}
