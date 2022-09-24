using System.Collections.Generic;

namespace CodingQuiz.DS.Graph.Lab4
{
	internal class GraphTraversalUsingMatrix
	{
		const int v = 5;
		int[,] arr = null;
		List<int> visited = null;

		private void Init()
		{
			arr = new int[5, 5] 
			{ 
				{ 0, 1, 1, 1, 0 }, 
				{ 1, 0, 0, 1, 1 }, 
				{ 1, 0, 0, 1, 0 }, 
				{ 1, 1, 1, 0, 1 }, 
				{ 0, 1, 0, 1, 0 } 
			};
		}

		private void BFS(int startingVertex = 0)
		{
			visited = new List<int>();
			Queue<int> queue = new Queue<int>();

			queue.Enqueue(startingVertex);

			while (queue.Count > 0)
			{
				var tempVertex = queue.Dequeue();

				if (!visited.Contains(tempVertex))
				{
					visited.Add(tempVertex);

					for (int i = 0; i < v; i++)
					{
						if (arr[tempVertex, i] == 1 && !visited.Contains(i))
						{
							queue.Enqueue(i);
						}
					}
				}
			}
		}

		private void DFS(int startingVertex = 0)
		{
			visited = new List<int>();
			Stack<int> stack = new Stack<int>();
			stack.Push(startingVertex);

			while (stack.Count > 0)
			{
				var tempVertex = stack.Pop();
				
				if (!visited.Contains(tempVertex))
				{
					visited.Add(tempVertex);

					for (int i = 0; i < v; i++)
					{
						if (arr[tempVertex, i] == 1 && !visited.Contains(i))
						{ 
							stack.Push(i);
						}
					}
				}
			}
		}

		private void Print()
		{
			

			for (int i = 0; i < visited.Count; i++)
			{
				System.Console.Write($"{visited[i]} ");
			}
		}

		public static void Execute()
		{
			GraphTraversalUsingMatrix graph = new GraphTraversalUsingMatrix();
			graph.Init();
			graph.BFS(0);
			System.Console.WriteLine("\nGraph BFS Traversal Using Matrix \n");
			graph.Print();
			System.Console.WriteLine("\n===========================");
			System.Console.WriteLine("\nGraph DFS Traversal Using Matrix \n");
			graph.DFS(0);
			graph.Print();
		}
	}
}


