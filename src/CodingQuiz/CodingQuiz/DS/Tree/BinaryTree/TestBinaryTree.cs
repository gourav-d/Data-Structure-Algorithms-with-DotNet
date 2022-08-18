using System;
using System.Collections.Generic;

namespace CodingQuiz.DS.Tree.BinaryTree
{
	[EntryClass("BinaryTree")]
	public class TestBinaryTree
	{
		[EntryMethod]
		public static void Entry()
		{
			BinaryTree bt = new BinaryTree();

			Node root = null;

			//List<int> x = new List<int> { 35, 5, 15, 30, 40, 38, 60 };
			//List<int> x = new List<int> { 100, 20, 200, 10, 30, 150, 300 };
			//List<int> x = new List<int> { 1, 2, 3, 4, 5, 6};
			List<int> x = new List<int> { 50, 30, 70, 20, 40, 60, 90 }; //Deletion Test

			root = bt.ConstructBinaryTree(x);


			Console.WriteLine($"Leaf Nodes Data Sum = {bt.SumOfAllLeafNodes(root, 0)}");
			Console.WriteLine($"\nInOrder Traversal :");
			bt.InOrderTraversal(root);

			Console.WriteLine($"\nPreOrder Traversal :");
			bt.PreOrderTraversal(root);

			Console.WriteLine($"\nPostOrder Traversal :");
			bt.PostOrderTraversal(root);

			bt.BreadthFirstSearchOnBinaryTree(root);

			bt.PrintTreeLevelOrder(root);

			//bt.RemoveOutsideRange(root, 20, 150); //Try to understand this code

			bt.ArrayToBinaryTree();

			bt.ArrayToBalancedBinarySearchTree();

			bt.TestDeletionOnBinarySearchTree();

			bt.TestBinaryTreeMaximumWidth();
		}
	}
}
