using System;
using System.Collections.Generic;

namespace CodingQuiz.DS.Graph.Lab3
{
	/// <summary>
	/// Graph Traversal Using List
	/// BFS & DFS
	/// </summary>
	public class GraphTraversalUsingList
	{
		public Dictionary<int, List<Edge>> Graphs { get; set; }
		public GraphTraversalUsingList()
		{
			Graphs = new Dictionary<int, List<Edge>>();

			Graphs.Add(0, new List<Edge> {
				new Edge { Vertice = 1, Weight = 1 },
				new Edge { Vertice = 2, Weight = 1 },
				new Edge { Vertice = 3, Weight= 1 }
			});

			Graphs.Add(1, new List<Edge> {
				new Edge { Vertice = 0, Weight = 1 },
				new Edge { Vertice = 5, Weight = 1 }
			});

			Graphs.Add(2, new List<Edge> {
				new Edge { Vertice = 0, Weight = 1 },
				new Edge { Vertice = 5, Weight = 1 }
			});

			Graphs.Add(3, new List<Edge> {
				new Edge { Vertice = 0, Weight = 1 },
				new Edge { Vertice = 4, Weight = 1 },
			});

			Graphs.Add(4, new List<Edge> {
				new Edge { Vertice = 3, Weight = 1 },
				new Edge { Vertice = 6, Weight = 1 }
			});

			Graphs.Add(5, new List<Edge> {
				new Edge { Vertice = 1, Weight = 1 },
				new Edge { Vertice = 2, Weight = 1 },
				new Edge { Vertice = 6, Weight= 1 }
			});

			Graphs.Add(6, new List<Edge> {
				new Edge { Vertice = 4, Weight = 1 },
				new Edge { Vertice = 5, Weight = 1 }
			});
		}

		public static void Execute()
		{
			GraphTraversalUsingList g = new GraphTraversalUsingList();
			g.BFSOnGraph();
			g.DFSOnGraph();
		}

		public void BFSOnGraph()
		{
			Console.WriteLine("\nBFS on Graph");
			var startVertex = 2;
			List<int> visitedItems = new List<int>();

			Queue<int> queue = new Queue<int>();
			queue.Enqueue(startVertex);
			visitedItems.Add(startVertex);

			while (queue.Count > 0)
			{
				var vertex = queue.Dequeue();
				Console.Write(vertex + " ");

				var edges = Graphs[vertex];
				foreach (var edge in edges)
				{
					if (!visitedItems.Contains(edge.Vertice))
					{
						queue.Enqueue(edge.Vertice);
						visitedItems.Add(edge.Vertice);
					}
				}
			}
		}

		public void DFSOnGraph()
		{
			var startVertex = 2;
			Stack<int> stack = new Stack<int>();
			List<int> visited = new List<int>();

			Console.WriteLine("\nDFS On Graph");

			R(startVertex, visited, Graphs);

		}

		public void R(int currentVerted, List<int> visited, Dictionary<int, List<Edge>> g)
		{
			if (visited.Contains(currentVerted))
			{
				return;
			}

			visited.Add(currentVerted);
			Console.Write(currentVerted + " ");

			var edges = g[currentVerted];

			foreach (var edge in edges)
			{
				R(edge.Vertice, visited, g);
			}

		}
		
		
	}

	public class Edge
	{
		public int Vertice { get; set; }
		public int Weight { get; set; }
	}
}
