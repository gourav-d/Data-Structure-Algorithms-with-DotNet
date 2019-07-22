using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DS.Sorting.Binary
{
	public class BinarySearchWithLoop
	{
		static void Find(int num = 80)
		{
			int[] data = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110 };
			int iteration = 0;
			int first = 0;
			int last = data.Length - 1;
			int mid = (first + last) / 2;

			do
			{
				iteration++;

				mid = (first + last) / 2;

				if (first > last)
				{
					Console.WriteLine("Data not available in array");
					break;
				}

				if (data[mid] == num)
				{
					Console.WriteLine($"Data {num} found at index {mid}");
					break;
				}
				else
				{
					if (data[mid] > num)
					{
						last = mid - 1;
					}
					else
					{
						first = mid + 1;
					}
				}


			} while (true);

			Console.WriteLine("Number of iteration " + iteration);
		}

		public static void Entry()
		{
			Find(100);
		}
	}
}
