using System;
using System.Collections.Generic;
using System.Linq;

namespace CodingQuiz.DS.Graph.Lab2
{
	/// <summary>
	/// Graph representation in Adjacency List
	/// </summary>
	internal static class GraphAdjacencyList
	{
		public static void Execute()
		{
			UnDirectedGraph.AdjacencyListUnDirectedGraph unDirectedGraph = new UnDirectedGraph.AdjacencyListUnDirectedGraph();
			unDirectedGraph.Execute();
			Console.WriteLine("\n=========================================");
			DirectedGraph.AdjacencyListDirectedGraph directedGraph = new DirectedGraph.AdjacencyListDirectedGraph();
			directedGraph.Execute();
		}
	}
}

namespace CodingQuiz.DS.Graph.Lab2.UnDirectedGraph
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
	 *			0 --------------   3
	 * 					   
	 * 
	 */

	public class AdjacencyGraph
	{
		public int Vertex;
		public AdjacencyGraph Next;
	}


	public class AdjacencyListUnDirectedGraph
	{
		int v = 5;

		List<AdjacencyGraph> _adjacencyGraph = new List<AdjacencyGraph>();


		public void Inti()
		{
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 0 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 1 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 2 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 3 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 4 });
		}

		public void AddVertex(int vertex)
		{
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = vertex });
		}

		public void AddEdge(int src, int dest)
		{
			var vertexNode = _adjacencyGraph.FirstOrDefault(e => e.Vertex == src);
			var newEdge = new AdjacencyGraph { Vertex = dest };

			if (vertexNode != null)
			{
				if (vertexNode.Next == null)
				{
					vertexNode.Next = newEdge;
				}
				else
				{
					var last = vertexNode.Next;
					while (last.Next != null)
					{
						last = last.Next;
					}

					last.Next = newEdge;
				}
			}
			else
			{
				throw new Exception("Vertex not exist");
			}
		}

		public void RemoveEdge(int src, int dist)
		{
			Remove(src, dist);
			Remove(dist, src);
		}

		private void Remove(int src, int dist)
		{
			Console.WriteLine($"\nRemoving edge between {src} and  {dist} vertices");
			var vertexNode = _adjacencyGraph.FirstOrDefault(e => e.Vertex == src);


			if (vertexNode != null)
			{
				if (vertexNode.Next == null)
				{
					Console.WriteLine("Exist doesn't exist");
					return;
				}
				else
				{
					var current = vertexNode;
					while (true)
					{
						if (current.Next.Vertex == dist)
						{
							var temp = current.Next;
							current.Next = temp.Next;
							break;
						}
						current = current.Next;
					}

				}
			}
			else
			{
				throw new Exception("Vertex not exist");
			}

		}

		public void Print()
		{
			Console.WriteLine("\nUnDirected Graph Adjacency List Representation");

			for (int i = 0; i < _adjacencyGraph.Count; i++)
			{
				Console.WriteLine();
				Console.Write($"{_adjacencyGraph[i].Vertex} ");

				var last = _adjacencyGraph[i];

				while (last.Next != null)
				{
					last = last.Next;
					Console.Write($"-> {last.Vertex} ");
				}
			}
		}

		public void Execute()
		{
			Inti();
			AddEdge(0, 1);
			AddEdge(1, 0);
			AddEdge(0, 2);
			AddEdge(2, 0);
			AddEdge(0, 3);
			AddEdge(3, 0);

			AddEdge(1, 3);
			AddEdge(3, 1);
			AddEdge(1, 4);
			AddEdge(4, 1);
			AddEdge(2, 3);
			AddEdge(3, 2);
			AddEdge(3, 4);
			AddEdge(4, 3);
			Print();

			RemoveEdge(0, 2);
			Print();
			RemoveEdge(1, 4);
			Print();
			RemoveEdge(3, 4);
			Print();
		}
	}
}

namespace CodingQuiz.DS.Graph.Lab2.DirectedGraph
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

	public class AdjacencyGraph
	{
		public int Vertex;
		public AdjacencyGraph Next;
	}


	public class AdjacencyListDirectedGraph
	{
		int v = 5;

		List<AdjacencyGraph> _adjacencyGraph = new List<AdjacencyGraph>();


		public void Inti()
		{
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 0 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 1 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 2 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 3 });
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = 4 });
		}

		public void AddVertex(int vertex)
		{
			_adjacencyGraph.Add(new AdjacencyGraph { Vertex = vertex });
		}

		public void AddEdge(int src, int dest)
		{
			var vertexNode = _adjacencyGraph.FirstOrDefault(e => e.Vertex == src);
			var newEdge = new AdjacencyGraph { Vertex = dest };

			if (vertexNode != null)
			{
				if (vertexNode.Next == null)
				{
					vertexNode.Next = newEdge;
				}
				else
				{
					var last = vertexNode.Next;
					while (last.Next != null)
					{
						last = last.Next;
					}

					last.Next = newEdge;
				}
			}
			else
			{
				throw new Exception("Vertex not exist");
			}
		}

		public void RemoveEdge(int src, int dist)
		{
			Console.WriteLine($"\nRemoving edge between {src} and  {dist} vertices");
			var vertexNode = _adjacencyGraph.FirstOrDefault(e => e.Vertex == src);


			if (vertexNode != null)
			{
				if (vertexNode.Next == null)
				{
					Console.WriteLine("Exist doesn't exist");
					return;
				}
				else
				{
					var current = vertexNode;
					while (true)
					{
						if (current.Next.Vertex == dist)
						{
							var temp = current.Next;
							current.Next = temp.Next;
							break;
						}
						current = current.Next;
					}

				}
			}
			else
			{
				throw new Exception("Vertex not exist");
			}

		}

		public void Print()
		{
			Console.WriteLine("\nDirected Graph Adjacency List Representation");

			for (int i = 0; i < _adjacencyGraph.Count; i++)
			{
				Console.WriteLine();
				Console.Write($"{_adjacencyGraph[i].Vertex } ");

				var last = _adjacencyGraph[i];

				while (last.Next != null)
				{
					last = last.Next;
					Console.Write($"-> {last.Vertex} ");
				}
			}
		}

		public void Execute()
		{
			Inti();
			AddEdge(0, 1);
			AddEdge(0, 2);
			AddEdge(0, 3);
			AddEdge(1, 3);
			AddEdge(1, 4);
			AddEdge(2, 3);
			AddEdge(3, 4);
			Print();
			RemoveEdge(0, 2);
			Print();
			RemoveEdge(1, 4);
			Print();
			RemoveEdge(3, 4);
			Print();
		}
	}
}
