 using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DS.Sorting.Bubble
{
	class BubbleSort
	{
		public void Sort(int[] data)
		{
			Console.WriteLine("Input: ");
			Print(data);

			for (int i = 0; i < data.Length - 2; i++)
			{
				//for (int j = 0; j <= (data.Length - 2); j++) //This will work but not optimal solution
				for (int j = 0; j <= (data.Length - 2 - i); j++) // This is an optimal solution
				{
					if (data[j] > data[j + 1])
					{
						//swap
						var temp = data[j + 1];
						data[j + 1] = data[j];
						data[j] = temp;
					}
					Print(data, j );
				}

				Console.WriteLine("\n Iteration: " + i);
				
			}

			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("\n\nOutput: ");
			Print(data);
			Console.ForegroundColor = ConsoleColor.White;
		}

		public void Print(int[] data, int iteration = -1)
		{
			Console.WriteLine("\n Iteration = " + iteration);
			foreach (var item in data)
			{
				Console.Write(item + " ");
			}
		}
	}

	public class TestBubbleSort
	{
		public static void Entry()
		{
			//Time Complexcity O(n*n)
			int[] data = new int[] { 200, 20, 150, 300, 10, 100, 400, 50, 90, 70, 500 };
			BubbleSort sort = new BubbleSort();			
			sort.Sort(data);
		}
	}
}
