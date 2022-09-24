using System;
using System.Collections.Generic;
using System.Linq;

namespace CodingQuiz.DS.Graph
{
	[EntryClass("Graph")]
	public class GraphQuiz
	{
		#region CountNumberOfIslands

		[EntryMethod]
		public static void Entry()
		{
			//Lab1.GraphAdjacencyMatrix.Execute();
			Lab2.GraphAdjacencyList.Execute();

			//GraphQuiz g1 = new GraphQuiz();
			//g1.CountNumberOfIslands();
		}

		public void CountNumberOfIslands()
		{
			//https://www.geeksforgeeks.org/find-number-of-islands/

			int[,] data = new int[,] {
				{ 1, 1, 0, 0, 0 },
				{ 0, 1, 0, 0, 1 },
				{ 1, 0, 0, 1, 1 },
				{ 0, 0, 0, 0, 0 },
				{ 1, 0, 1, 0, 1 },
			}; //Output = 6

			//int[,] data = new int[,] {
			//	{ 0, 0, 0 },
			//	{ 1, 1, 0 },
			//	{ 1, 1, 0 },
			//	{ 0, 0, 1 },
			//	{ 0, 0, 1 },
			//	{ 1, 1, 0 }
			//}; //Output = 1

			//int[,] data = new int[,] {
			//	{ 1, 0, 0, 0, 0, 0 },
			//	{ 1, 0, 1, 1, 1, 1 },
			//	{ 0, 0, 0, 0, 0, 0 },
			//	{ 1, 1, 1, 0, 1, 1 },
			//	{ 1, 1, 1, 0, 1, 1 },
			//	{ 0, 0, 0, 0, 1, 1 }
			//}; //Output = 4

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
						visited  = Traverse(i, j, data, visited);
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

		public List<Tuple<int, int>> Traverse(int i, int j, int[,] data, List<Tuple<int, int>> visited)
		{
			int rowMax = data.GetLength(0);
			int colMax = data.GetLength(1);

			if (i >= rowMax || j >= colMax || i < 0 || j < 0)
			{
				return visited;
			}

			if (data[i, j] == 1 && !visited.Any(e => e.Item1 == i && e.Item2 == j))
			{
				visited.Add(Tuple.Create(i, j));
				visited = Traverse(i , j + 1, data, visited);//right
				visited = Traverse(i, j - 1, data, visited);//left
				visited = Traverse(i + 1, j, data, visited);//down, 
				//we will not consider UP traversal because we are already coming from top to bottom with the help of loop.
				//So, we already covered that scenario
				visited = Traverse(i - 1, j + 1, data, visited);//diagonally upper right
				visited = Traverse(i + 1, j + 1, data, visited);//diagonally lower right
				visited = Traverse(i - 1, j - 1, data, visited);//diagonally upper left
				visited = Traverse(i + 1, j - 1, data, visited);//diagonally lower left 
			}

			return visited;
		}
		#endregion
	}
}
