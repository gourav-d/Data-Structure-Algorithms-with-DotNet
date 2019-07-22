using System;

namespace CodingQuiz.DS.Sorting.Selection
{
	class SelectionSort
	{
		public void Sort(int[] data)
		{
			Console.WriteLine("Input: ");
			Print(data);

			int minIndex = -1;

			for (int i = 0; i < data.Length - 1; i++)
			{
				minIndex = i;
				for (int j = i; j < data.Length - 1; j++)
				{
					if (data[minIndex] > data[j])
					{
						minIndex = j;
					}

					//Console.WriteLine("");
					Print(data, j);
				}

				//if (i == minIndex)
				//	continue;
				//Swap
				var temp = data[i];
				data[i] = data[minIndex];
				data[minIndex] = temp;

				Console.WriteLine("");
				Print(data, i);
			}

			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("\n\nOutput:");
			Print(data);
			Console.ForegroundColor = ConsoleColor.White;
			
		}

		public void Print(int[] data, int iteration = -1)
		{
			if (iteration != -1)
				Console.WriteLine("\n Iteration = " + iteration);

			foreach (var item in data)
			{
				Console.Write(item + " ");
			}
		}
	}
	public class TestSelectionSort
	{
		public static void Entry()
		{
			int[] data = new int[] { 200, 20, 150, 300, 10, 100, 400, 50, 90, 70, 500 };
			SelectionSort sort = new SelectionSort();
			sort.Sort(data);
		}
	}
}
