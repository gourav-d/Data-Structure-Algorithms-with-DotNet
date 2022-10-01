using System;
using System.Collections.Generic;
using System.Linq;

namespace CodingQuiz.DS.Graph.Lab5
{
	/*
	https://www.geeksforgeeks.org/find-number-of-islands/

	int[,] data = new int[,] {
		{ 1, 1, 0, 0, 0 },
		{ 0, 1, 0, 0, 1 },
		{ 1, 0, 0, 1, 1 },
		{ 0, 0, 0, 0, 0 },
		{ 1, 0, 1, 0, 1 },
	}; //Output = 5

	int[,] data = new int[,] {
		{ 0, 0, 0 },
		{ 1, 1, 0 },
		{ 1, 1, 0 },
		{ 0, 0, 1 },
		{ 0, 0, 1 },
		{ 1, 1, 0 }
	}; //Output = 1

	int[,] data = new int[,] {
		{ 1, 0, 0, 0, 0, 0 },
		{ 1, 0, 1, 1, 1, 1 },
		{ 0, 0, 0, 0, 0, 0 },
		{ 1, 1, 1, 0, 1, 1 },
		{ 1, 1, 1, 0, 1, 1 },
		{ 0, 0, 0, 0, 1, 1 }
	}; //Output = 4

	*/

	internal class FindNumberOfIslandsUsingSameArrary
	{
		#region CountNumberOfIslands

		public static void Execute()
		{
			Console.WriteLine("\nFind number of Islands using same array");
			int[,] data = new int[,]
			{
				{ 1, 1, 0, 0, 0 },
				{ 0, 1, 0, 0, 1 },
				{ 1, 0, 0, 1, 1 },
				{ 0, 0, 0, 0, 0 },
				{ 1, 0, 1, 0, 1 },
			}; //Output = 5

			CountNumberOfIslands(data);

			Console.WriteLine("\n==============================");

			data = new int[,]
			{
				{ 0, 0, 0 },
				{ 1, 1, 0 },
				{ 1, 1, 0 },
				{ 0, 0, 1 },
				{ 0, 0, 1 },
				{ 1, 1, 0 }
			}; //Output = 1
			CountNumberOfIslands(data);
			Console.WriteLine("\n==============================");

			data = new int[,]
			{
				{ 1, 0, 0, 0, 0, 0 },
				{ 1, 0, 1, 1, 1, 1 },
				{ 0, 0, 0, 0, 0, 0 },
				{ 1, 1, 1, 0, 1, 1 },
				{ 1, 1, 1, 0, 1, 1 },
				{ 0, 0, 0, 0, 1, 1 }
			};//Output = 4
			CountNumberOfIslands(data);
			Console.WriteLine("\n==============================");
		}

		private static void Print(int[,] arr)
		{
			int row = arr.GetLength(0);
			int col = arr.GetLength(1);

			for (int i = 0; i < row; i++)
			{
				for (int j = 0; j < col; j++)
				{
					Console.Write($"{arr[i, j]}  ");
				}
				Console.WriteLine();
			}
		}

		public static void CountNumberOfIslands(int[,] data)
		{
			Print(data);

			int rowMax = data.GetLength(0);
			int colMax = data.GetLength(1);

			List<Tuple<int, int>> visited = new List<Tuple<int, int>>();
			int islandCount = 0;

			for (int i = 0; i < rowMax; i++)
			{
				for (int j = 0; j < colMax; j++)
				{
					if (!visited.Any(e => e.Item1 == i && e.Item2 == j) && data[i, j] == 1)
					{
						Traverse(i, j, data, visited);
						islandCount++;
					}
				}
			}

			Console.WriteLine($"Numer of Island: {islandCount}");

		}

		/*
				00	01	02	03	04
				10	11	12	13	14
				20	21	22	23	24
				30	31	32	33	34
				40	41	42	43	44
				50	51	52	53	54
		*/

		private static void Traverse(int i, int j, int[,] data, List<Tuple<int, int>> visited)
		{
			int rowMax = data.GetLength(0);
			int colMax = data.GetLength(1);

			if (i >= rowMax || j >= colMax || i < 0 || j < 0)
			{
				return;
			}

			if (data[i, j] == 1 && !visited.Any(e => e.Item1 == i && e.Item2 == j))
			{
				visited.Add(Tuple.Create(i, j));
				Traverse(i, j + 1, data, visited);//right
				Traverse(i, j - 1, data, visited);//left
				Traverse(i + 1, j, data, visited);//down,
				Traverse(i - 1, j + 1, data, visited);//diagonally upper right
				Traverse(i + 1, j + 1, data, visited);//diagonally lower right
				Traverse(i - 1, j - 1, data, visited);//diagonally upper left
				Traverse(i + 1, j - 1, data, visited);//diagonally lower left 
			}

			return;
		}
		#endregion
	}
}
