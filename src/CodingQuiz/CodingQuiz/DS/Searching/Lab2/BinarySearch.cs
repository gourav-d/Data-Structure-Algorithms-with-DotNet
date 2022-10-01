using System;

namespace CodingQuiz.DS.Searching.Lab2
{
	/// <summary>
	/// Best Time Complexity: O(1)
	/// Worst Time Complexity: O(n)
	/// We can use linear search when array is unsorted.
	/// </summary>
	internal class BinarySearch
	{
		public static void Execute()
		{
			Common.WriteToConsole("\nBinary Search using recursion");
			int[] arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			int findKey = 50;
			Print(arr, findKey);
			Find(arr, findKey);
			Console.WriteLine("\n==============================");

			arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			findKey = 70;
			Print(arr, findKey);
			Find(arr, findKey);
			Console.WriteLine("\n==============================");

			arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			findKey = 90;
			Print(arr, findKey);
			Find(arr, findKey);

			Console.WriteLine("\n==============================");

			Common.WriteToConsole("\nBinary Search using loop");
			arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			findKey = 50;
			Print(arr, findKey);
			Loop(arr, findKey);
			Console.WriteLine("\n==============================");

			arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			findKey = 70;
			Print(arr, findKey);
			Loop(arr, findKey);
			Console.WriteLine("\n==============================");

			arr = new int[] { 10, 23, 45, 70, 90, 100, 111, 123 };
			findKey = 90;
			Print(arr, findKey);
			Loop(arr, findKey);

			Console.WriteLine("\n==============================");
		}

		private static void Print(int[] arr, int key)
		{
			Console.WriteLine($"Find Key: {key}");
			Console.WriteLine("Array Elements: ");
			for (int i = 0; i < arr.Length; i++)
			{
				Console.Write($"{arr[i]} ");
			}

			Console.WriteLine("\n");
		}

		private static void Find(int[] arr, int key)
		{
			int start = 0;
			int end = arr.Length - 1;
			Recursion(arr, start, end, key);
		}

		private static void Recursion(int[] arr, int s, int e, int key)
		{
			if (e < s)
			{
				Console.WriteLine($"Key {key} not found");
				return;
			}

			//if (arr[s] == key)
			//{
			//	Console.WriteLine($"Key{key} Found at index {s}");
			//	return;
			//}

			//if (arr[e] == key)
			//{
			//	Console.WriteLine($"Key{key} Found at index {e}");
			//	return;
			//}

			int mid = (s + e) / 2;

			if (arr[mid] == key)
			{
				Console.WriteLine($"Key {key} Found at index {mid}");
				return;
			}
			else if (arr[mid] > key)
			{
				e = mid - 1;
			}
			else
			{
				s = mid + 1;
			}

			Recursion(arr, s, e, key);
		}

		private static void Loop(int[] arr, int key)
		{
			int start = 0;
			int end = arr.Length - 1;
			int mid = -1;

			while (end >= start)
			{
				mid = (start + end) / 2;

				if (arr[mid] == key)
				{
					Console.WriteLine($"Key {key} Found at index {mid}");
					break;
				}
				else if (arr[mid] > key)
				{
					end = mid - 1;
				}
				else
				{
					start = mid + 1;
				}
			}

			if (end < start)
			{
				Console.WriteLine($"Key {key} not found");
			}
		}
	}
}
