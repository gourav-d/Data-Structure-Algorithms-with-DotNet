using System;

namespace CodingQuiz.DS.Searching.Lab1
{
	/// <summary>
	/// Best Time Complexity: O(1)
	/// Worst Time Complexity: O(n)
	/// We can use linear search when array is unsorted.
	/// </summary>
	internal class LinearSearch
	{
		public static void Execute()
		{
			Common.WriteToConsole("\nLinear Search");
			int[] arr = new int[] { 10, 30, 60, 70, 50 }; //Output = 4
			int findKey = 50;
			Find(arr, findKey);

			arr = new int[] { 10, 30, 60, 70, 50 }; //Output = 3
			findKey = 70;
			Find(arr, findKey);

			arr = new int[] { 10, 30, 60, 70, 50 }; //Output = NA
			findKey = 90;
			Find(arr, findKey);

			Console.WriteLine("\n==============================");
		}

		public static void Find(int[] arr, int key)
		{
			int i = 0;
			for (; i < arr.Length; i++)
			{
				if (arr[i] == key)
				{
					Console.WriteLine($"Key {key} found at index {i}");
					return;
				}
			}

			if (i >= arr.Length)
			{
				Console.WriteLine($"Key {key} not found");
			}
		}
	}
}
