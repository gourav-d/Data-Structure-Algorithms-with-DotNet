using System;
using System.Collections.Generic;
using System.Linq;
using CodingQuiz.Utility;

namespace CodingQuiz.DS.Tree.BinaryTree
{
	public class Node
	{
		public Node LeftChildrens;
		public Node RightChilrens;
		public int Data;
	}

	public class BinaryTree
	{
		#region CreateBinarySearchTree

		/*
			Create Binary Search Tree(BST)
		*/

		public Node ConstructBinaryTree(List<int> data)
		{
			Node root = null;
			foreach (var item in data)
			{
				root = AddNode(root, item);
			}

			return root;
		}

		public Node AddNode(Node node, int data)
		{
			var newNode = new Node { Data = data };
			if (node == null)
			{
				node = newNode;
			}

			if (node.Data > data)
			{
				node.LeftChildrens = AddNode(node.LeftChildrens, data);
			}

			if (node.Data < data)
			{
				node.RightChilrens = AddNode(node.RightChilrens, data);
			}

			return node;
		} 
		#endregion

		#region LeafNodesSum
		/*
			Sum of All the leaf node data
		*/
		public int SumOfAllLeafNodes(Node node, int sum)
		{
			if (node.LeftChildrens == null && node.RightChilrens == null)
				return node.Data + sum;

			if (node.LeftChildrens != null)
			{
				sum = SumOfAllLeafNodes(node.LeftChildrens, sum);
			}

			if (node.RightChilrens != null)
			{
				sum = SumOfAllLeafNodes(node.RightChilrens, sum);
			}

			return sum;
		}
		#endregion

		#region InOrderTraversal
		/*
			 InOrder Traversal -> Left, Root, Right
		*/

		public void InOrderTraversal(Node node)
		{
			if (node == null)
				return;

			InOrderTraversal(node.LeftChildrens);
			Console.Write(node.Data + " ");
			InOrderTraversal(node.RightChilrens);
		}

		#endregion

		#region PreOrderTraversal
		/*
			 InOrder Traversal -> Left, Root, Right
		*/

		public void PreOrderTraversal(Node node)
		{
			if (node == null)
				return;

			Console.Write(node.Data + " ");
			PreOrderTraversal(node.LeftChildrens);
			PreOrderTraversal(node.RightChilrens);
		}

		#endregion

		#region PostOrder Traversal
		/*
			 InOrder Traversal -> Left, Root, Right
		*/

		public void PostOrderTraversal(Node node)
		{
			if (node == null)
				return;

			PostOrderTraversal(node.LeftChildrens);
			PostOrderTraversal(node.RightChilrens);
			Console.Write(node.Data + " ");
		}

		#endregion

		#region BreadthFirstSearchOnBinaryTree
		public void BreadthFirstSearchOnBinaryTree(Node root)
		{
			Console.WriteLine("\nBreadth First Search(BFS): ");
			Queue<Node> nodeQueue = new Queue<Node>();

			nodeQueue.Enqueue(root);

			while (nodeQueue.Count > 0)
			{
				var node = nodeQueue.Dequeue();

				Console.Write(node.Data + " ");

				if (node.LeftChildrens != null)
				{
					nodeQueue.Enqueue(node.LeftChildrens);
				}

				if (node.RightChilrens != null)
				{
					nodeQueue.Enqueue(node.RightChilrens);
				}
			}
		}
		#endregion

		#region PrintTreeLevelOrder
		/*
			N0
			N11 N12
			N21	N22 N21 N24
		*/
		public void PrintTreeLevelOrder(Node root)
		{
			Console.WriteLine("\n PrintTreeLevelOrder");
			Dictionary<int, string> lst = new Dictionary<int, string>();
			int counter = 1;
			Queue<Node> queue = new Queue<Node>();
			queue.Enqueue(root);
			lst.Add(counter, root.Data.ToString());
			Queue<Node> temQueue = new Queue<Node>();

			while (queue.Count > 0)
			{
				counter++;

				foreach (var item in queue)
				{
					Console.Write($"{item.Data} ");
				}

				foreach (var x in queue.ToList())
				{
					var node = queue.Dequeue();
					if (node.LeftChildrens != null)
					{
						queue.Enqueue(node.LeftChildrens);
					}

					if (node.RightChilrens != null)
					{
						queue.Enqueue(node.RightChilrens);
					}
				}

				Console.Write($"\n");
			}
		}
		#endregion

		#region RemoveOutsideRange
		// Removes all nodes having value  
		// outside the given range and  
		// returns the root of modified tree  
		public Node RemoveOutsideRange(Node root, int min, int max)
		{
			// BASE CASE  
			if (root == null)
			{
				return null;
			}

			// FIRST FIX THE LEFT AND  
			// RIGHT SUBTREE OF ROOT  
			root.LeftChildrens = RemoveOutsideRange(root.LeftChildrens,
										min, max);
			root.RightChilrens = RemoveOutsideRange(root.RightChilrens,
											min, max);

			// NOW FIX THE ROOT. THERE ARE  
			// TWO POSSIBLE CASES FOR THE ROOT  
			// 1. a) Root's key is smaller than  
			// min value(root is not in range)  
			if (root.Data < min)
			{
				Node rchild = root.RightChilrens;
				root = null;
				return rchild;
			}

			// 1. b) Root's key is greater than  
			// max value (Root is not in range)  
			if (root.Data > max)
			{
				Node lchild = root.LeftChildrens;
				root = null;
				return lchild;
			}

			// 2. Root in range  
			return root;
		}
		#endregion

		#region SortedArrayToBinaryTree
		/*
			It is a binary tree not binary search tree.

			If we observe carefully we can see that if parent node is at index i 
			in the array then the left child of that node is at index (2*i + 1) 
			and right child is at index (2*i + 2) in the array.
		*/

		public void ArrayToBinaryTree()
		{
			int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

			Node root = null;
			root = InserToBT(root, data, 0);
		}

		public Node InserToBT(Node root, int[] data, int index)
		{
			if (index >= data.Length)
			{
				return null;
			}

			if (root == null)
			{
				root = new Node { Data = data[index] };
			}

			root.LeftChildrens = InserToBT(root.LeftChildrens, data, (2 * index + 1));
			root.RightChilrens = InserToBT(root.RightChilrens, data, (2 * index + 2));

			return root;
		}

		#endregion

		#region SortedArrayToBalancedBinarySearchTree

		public void ArrayToBalancedBinarySearchTree()
		{
			int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

			Node root = null;
			root = InsertBalancedBST(root, data, 0, data.Length - 1);
		}

		public Node InsertBalancedBST(Node root, int[] data, int first, int last)
		{
			if (first > last)
			{
				return null;
			}

			int mid = (first + last) / 2;

			if (root == null)
			{
				root = new Node { Data = data[mid] };
			}

			root.LeftChildrens = InsertBalancedBST(root.LeftChildrens, data, first, mid - 1);
			root.RightChilrens = InsertBalancedBST(root.RightChilrens, data, mid + 1, last);

			return root;
		}

		#endregion

		#region DeletionOnBinarySearchTree
		//Refer this link https://www.geeksforgeeks.org/binary-search-tree-set-2-delete/

		public void TestDeletionOnBinarySearchTree()
		{

			Common.WriteToConsole("DeletionOnBinarySearchTree");
			//List<int> data = new List<int> { 50, 30, 70, 20, 40, 60, 90 };// delete 20, 30 & 50
			List<int> data = new List<int> { 60, 26, 85, 15, 50, 66, 45, 40, 33, 36 }; 
			var root = ConstructBinaryTree(data);
			Common.WriteToConsole("Input: ");
			Common.WriteToConsole(data.ToArray());

			Console.WriteLine(Environment.NewLine);
			InOrderTraversal(root);
			Console.WriteLine(Environment.NewLine);
			root = DeletionOnBinarySearchTree(root, 26);
			Console.WriteLine(Environment.NewLine);
			InOrderTraversal(root);
			Console.WriteLine(Environment.NewLine);
			root = DeletionOnBinarySearchTree(root, 30);
			Console.WriteLine(Environment.NewLine);
			InOrderTraversal(root);
			Console.WriteLine(Environment.NewLine);
			root = DeletionOnBinarySearchTree(root, 50);
			Console.WriteLine(Environment.NewLine);
			InOrderTraversal(root);
		}

		Node DeletionOnBinarySearchTree(Node root, int data)
		{
			if (root == null)
				return root;

			if (root.Data > data)
			{
				root.LeftChildrens = DeletionOnBinarySearchTree(root.LeftChildrens, data);
			}
			else if(root.Data < data)
			{
				root.RightChilrens = DeletionOnBinarySearchTree(root.RightChilrens, data);
			}
			else
			{
				if (root.LeftChildrens == null && root.RightChilrens == null)
				{
					//Case: When node doesn't have any childrens
					return null;
				}
				else if (root.LeftChildrens != null && root.RightChilrens == null)
				{
					//Case: When node having only 1 child in the left side
					var tempNode = root.LeftChildrens;
					root = null;
					return tempNode;
				}
				else if (root.LeftChildrens == null && root.RightChilrens != null)
				{
					//Case: When node having only 1 child in the right side
					var tempNode = root.RightChilrens;
					root = null;
					return tempNode;
				}
				else
				{
					//Case: When node is having 2 childrens(left & right side)
					//Inorder successor can be obtained by finding the minimum value in right child of the node.
					root.Data = MinValueOfaTree(root.RightChilrens);
					root.RightChilrens = DeletionOnBinarySearchTree(root.RightChilrens, root.Data);
				}

			}



			return root;
		}

		int MinValueOfaTree(Node root)
		{
			int minVal = root.Data;
			if (root.LeftChildrens != null)
				minVal = MinValueOfaTree(root.LeftChildrens);
			return minVal;
		}

		#endregion

		#region BinaryTreeMaximumWidth


		public void TestBinaryTreeMaximumWidth()
		{
			List<int> x = new List<int> { 50, 30, 70, 20, 40, 60, 55, 90 }; //Deletion Test

			Node root = ConstructBinaryTree(x);
			var maxWidth = BinaryTreeMaximumWidthWithRecursion(root, 0, 0);
			Console.WriteLine($"Binary Tree Maximum Width With Recursion Solution 1: {maxWidth}");

			maxWidth = BinaryTreeMaximumWidthWithQueue(root);
			Console.WriteLine($"Binary Tree Maximum Width With Queue Solution 2: {maxWidth}");
		}

		/*
			BinaryTreeMaximumWidth Solution 1 using recursion
		*/
		public int BinaryTreeMaximumWidthWithRecursion(Node root, int maxWidth, int level)
		{
			//update only setwidth when level in more than current value

			if (root == null)
			{
				return maxWidth;
			}

			level = level + 1;
			if (level > maxWidth)
			{
				maxWidth = level;
			}

			maxWidth = BinaryTreeMaximumWidthWithRecursion(root.LeftChildrens, maxWidth, level);
			maxWidth = BinaryTreeMaximumWidthWithRecursion(root.RightChilrens, maxWidth, level);
			level--;
			Console.WriteLine(maxWidth);
			return maxWidth;
		}

		/*
			BinaryTreeMaximumWidth Solution 1 using Queue
		*/
		public int BinaryTreeMaximumWidthWithQueue(Node root)
		{
			int maxWidth = 0;

			if (root == null)
			{
				return maxWidth;
			}

			Queue<Node> queue = new Queue<Node>();

			queue.Enqueue(root);
			maxWidth++;


			while (queue.Count > 0)
			{
				List<Node> temp = new List<Node>();

				foreach (var item in queue.ToList())
				{
					temp.Add(item);
				}

				if (maxWidth < temp.Count)
				{
					maxWidth = temp.Count;
				}

				while (queue.Count > 0)
				{
					queue.Dequeue();
				}

				foreach (var item in temp)
				{
					if (item.LeftChildrens != null)
						queue.Enqueue(item.LeftChildrens);

					if (item.RightChilrens != null)
						queue.Enqueue(item.RightChilrens);
				}

				temp.Clear();
			}

			
			return maxWidth;
		}



		#endregion
	}
}

