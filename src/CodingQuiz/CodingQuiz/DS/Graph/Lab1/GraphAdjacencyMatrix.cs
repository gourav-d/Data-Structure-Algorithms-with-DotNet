using System;

namespace CodingQuiz.DS.Graph.Lab1
{
	/// <summary>
	/// Graph representation in Adjacency Matrix
	/// </summary>
	internal static class GraphAdjacencyMatrix
	{
		public static void Execute()
		{
			UnDirectedGraph.AdjacencyMatrixUnDirectedGraph unDirectedGraph = new UnDirectedGraph.AdjacencyMatrixUnDirectedGraph();
			unDirectedGraph.Execute();
			Console.WriteLine("=========================================");
			DirectedGraph.AdjacencyMatrixDirectedGraph directedGraph = new DirectedGraph.AdjacencyMatrixDirectedGraph();
			directedGraph.Execute();
		}
	}
}

namespace CodingQuiz.DS.Graph.Lab1.UnDirectedGraph
{
	/*
	 *			0 --------------   1
	 *			|\					| \
	 *			| \					|  \
	 *			|  \				|   \
	 *			|   \				|    \
	 *			|	 \				|      4
	 *			|	  \				|	 /
	 *			|	   \			|   /
	 *			|	    \			|  /
	 *			|		 \			| /
	 *					  \			 
	 *			0 -------------->   3
	 * 					   
	 * 
	 */


	public class AdjacencyMatrixUnDirectedGraph
	{
		int v = 5;
		int[,] graph = new int[5, 5];

		private void Init()
		{
			for (int i = 0; i < v; i++)
			{
				for (int j = 0; j < v; j++)
				{
					graph[i, j] = 0;
				}
			}
		}


		private void AddEdge(int src, int dist)
		{
			graph[src, dist] = 1;
			graph[dist, src] = 1;
		}

		private void RemoveEdge(int src, int dist)
		{
			Console.WriteLine($"Removing edge between {src} and  {dist} vertices");
			graph[src, dist] = 0;
			graph[dist, src] = 0;
		}

		private bool HasEdge(int src, int dist)
		{
			if (graph[src, dist] == 1 && graph[dist, src] == 1)
			{
				Console.WriteLine($"Edge exist between {src} and  {dist} vertices");
				return true;
			}

			Console.WriteLine($"Edge not exist between {src} and  {dist} vertices");
			return false;
		}

		private void CreateDirectedGrapht()
		{
			AddEdge(0, 1);
			AddEdge(0, 2);
			AddEdge(0, 3);
			AddEdge(1, 3);
			AddEdge(1, 4);
			AddEdge(2, 3);
			AddEdge(3, 4);
		}

		private void PrintGraph()
		{
			Console.WriteLine("UnDirected Graph Adjacency Matrix Representation");

			for (int i = 0; i < v; i++)
			{
				for (int j = 0; j < v; j++)
				{
					Console.Write($"{graph[i, j]}  ");
				}
				Console.WriteLine();
			}
		}

		public void Execute()
		{
			Init();
			CreateDirectedGrapht();
			PrintGraph();
			HasEdge(4, 3);
			HasEdge(3, 4);
			RemoveEdge(3, 4);
			HasEdge(3, 4);
			PrintGraph();
		}
	}
}


namespace CodingQuiz.DS.Graph.Lab1.DirectedGraph
{
	/*
	 *			0 -------------->   1
	 *			|\					| \
	 *			| \					|  \
	 *			|  \				|   \
	 *			|   \				|    \
	 *			|	 \				|     > 4
	 *			|	  \				|	 /
	 *			|	   V			|   /
	 *			|	    \			|  /
	 *			|		 \			| /
	 *			V		  \			V >
	 *			0 -------------->   3
	 * 					   
	 * 
	 */


	public class AdjacencyMatrixDirectedGraph
	{
		int v = 5;
		int[,] graph = new int[5, 5];

		private void Init()
		{
			for (int i = 0; i < v; i++)
			{
				for (int j = 0; j < v; j++)
				{
					graph[i, j] = 0;
				}
			}
		}


		private void AddEdge(int src, int dist)
		{
			graph[src, dist] = 1;
		}

		private void RemoveEdge(int src, int dist)
		{
			Console.WriteLine($"Removing edge between {src} and  {dist} vertices");
			graph[src, dist] = 0;
		}

		private bool HasEdge(int src, int dist)
		{
			if (graph[src, dist] == 1)
			{
				Console.WriteLine($"Edge exist between {src} and  {dist} vertices");
				return true;
			}

			Console.WriteLine($"Edge not exist between {src} and  {dist} vertices");
			return false;
		}

		private void CreateDirectedGrapht()
		{
			AddEdge(0, 1);
			AddEdge(0, 2);
			AddEdge(0, 3);
			AddEdge(1, 3);
			AddEdge(1, 4);
			AddEdge(2, 3);
			AddEdge(3, 4);
		}

		private void PrintGraph()
		{
			Console.WriteLine("Directed Graph Adjacency Matrix Representation");

			for (int i = 0; i < v; i++)
			{
				for (int j = 0; j < v; j++)
				{
					Console.Write($"{graph[i, j]}  ");
				}
				Console.WriteLine();
			}
		}

		public void Execute()
		{
			Init();
			CreateDirectedGrapht();
			PrintGraph();
			HasEdge(4, 3);
			HasEdge(3, 4);
			RemoveEdge(3, 4);
			HasEdge(3, 4);
			PrintGraph();
		}
	}
}