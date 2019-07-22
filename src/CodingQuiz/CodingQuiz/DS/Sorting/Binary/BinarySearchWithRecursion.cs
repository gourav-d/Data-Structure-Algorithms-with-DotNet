using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DS.Sorting.Binary
{
	public class BinarySearchWithRecursion
	{
		public static void Entry()
		{
			int[] data = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110 };
			Find(10, data, 0, data.Length - 1);
		}

		static void Find(int num, int[] list, int first, int last)
		{
			int mid = (first + last) / 2;

			if (first > last)
			{
				Console.WriteLine("Data not available in array");
				return;
			}

			if (list[mid] == num)
			{
				Console.WriteLine($"Data {num} found at index {mid}");
			}
			else
			{
				if (list[mid] > num)
				{
					Find(num, list, first, mid - 1);
				}
				else
				{
					Find(num, list, mid + 1, last);
				}
			}
		}
	}
}
