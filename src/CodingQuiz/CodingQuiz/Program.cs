global using CodingQuiz.Utility;
using System;
using System.Collections.Generic;
using System.Linq;


namespace CodingQuiz
{
	class Program
	{
		static void Main()
		{
			//MInCoinChangeProblem mInCoinChangeProblem = new MInCoinChangeProblem();
			//mInCoinChangeProblem.Execute();
			MethodInvokerEngine methodInvoker = new MethodInvokerEngine();
            //methodInvoker.Invoke("Builder");
            //methodInvoker.Invoke("Decorator");
            //methodInvoker.Invoke("ChainOfResponsibility");
            //methodInvoker.Invoke("Decorator");
            //methodInvoker.Invoke("Factory");
            //methodInvoker.Invoke("Visitor");
            //methodInvoker.Invoke("Graph");
            //methodInvoker.Invoke("BinaryTree");
            //methodInvoker.Invoke("Anagram");
            //methodInvoker.Invoke("LSP");
            //methodInvoker.Invoke("LeftRightRotation");
            //methodInvoker.Invoke("PairSum");
            //methodInvoker.Invoke("SentenceReversal");
            //methodInvoker.Invoke("StringCompression");
            //methodInvoker.Invoke("StringReversal");
            //methodInvoker.Invoke("UniqueCharactersInAString");
            //methodInvoker.Invoke("Searching");
            //methodInvoker.Invoke("Hashing");
            methodInvoker.Invoke("Cascade");

            //DP.ChainOfResponsibility.Lab1.TestCoR.Entry();
            //TestLSP.LSPEntry();
            //DP.Factory.TestFactory.FactoryEntry();
            //DP.Decorator.TestDecorator.DecoratorEntry();
            //TestCasecade.CasecadeEntry();
            //CodingQuiz.DS.Graph.GraphQuiz.Entry();
            //CodingQuiz.DS.Sorting.Quick.QuickSort.Entry();
            //System.Diagnostics.Process.Start("CMD.exe", "echo hello");
            //Quiz.Array.SentenceReversal.Entry();
            //BinarySearchTreeDeletion.BinarySearchTree.Entry();
            //CodingQuiz.DS.Sorting.Bubble.TestBubbleSort.Entry();
            //CodingQuiz.DS.Sorting.Selection.TestSelectionSort.Entry();
            //CodingQuiz.DS.Graph.Graph.Entry();
            //DFS.TestDFS.Entry();
            //CodingQuiz.DS.Tree.BinaryTree.TestBinaryTree.Entry();
            //CodingQuiz.DS.Sorting.Binary.BinarySearchWithLoop.Entry();
            //DesignPatternsCommand.Demo.Entry();
            //CodingQuiz.DS.Tree.BinaryTree.TestBinaryTree.Entry();

            //Console.WriteLine("Hello World!");
            Console.ReadKey();
		}
	}
}

namespace VisitorDP
{
	public interface IAnimal
	{
		void MakeSound();
		void MakeSound(Dog dog);
		void MakeSound(Cat cat);
		//void MCatAndDogSound(Dog dog);
		//void MDogAndCatSound(Cat cat);
	}

	public class Cat : IAnimal
	{
		public void MakeSound()
		{
			Console.WriteLine("Cat make noice");
		}

		public void MakeSound(Dog dog)
		{
			throw new NotImplementedException();
		}

		public void MakeSound(Cat cat)
		{
			throw new NotImplementedException();
		}

		//public void MCatAndDogSound(Dog dog)
		//{
		//	Console.WriteLine("Cat Object: MCatAndDogSound");
		//}

		//public void MDogAndCatSound(Cat cat)
		//{
		//	Console.WriteLine("Cat Object: MDogAndCatSound");
		//}
	}

	public class Dog : IAnimal
	{
		public void MakeSound()
		{
			Console.WriteLine("Dog make noice");
		}

		public void MakeSound(Dog dog)
		{
			throw new NotImplementedException();
		}

		public void MakeSound(Cat cat)
		{
			throw new NotImplementedException();
		}

		//public void MCatAndDogSound(Dog dog)
		//{
		//	Console.WriteLine("Dog Object: MCatAndDogSound");
		//}

		//public void MDogAndCatSound(Cat cat)
		//{
		//	Console.WriteLine("Dog Object: MDogAndCatSound");
		//}
	}

	public class TestVisitor
	{
		public static void VisitorEntry()
		{
			IAnimal dog = new Dog();
			IAnimal cat = new Cat();

			dog.MakeSound();
			cat.MakeSound();

			//dog.MakeSound(cat); // <<==Double dispatch problem
			//dog.MDogAndCatSound(cat);
		}
	}


}

namespace Test
{
	public interface IBar { }
	public class Bar : IBar { }
	public sealed class FooBar : Bar { }

	// Simple helper for demonstration
	public static class ConsolePrinter
	{
		public static void Print(IBar item)
		{
			Console.WriteLine("IBar");
		}

		public static void Print(Bar item)
		{
			Console.WriteLine("Bar");
		}

		public static void Print(FooBar item)
		{
			Console.WriteLine("FooBar");
		}
	}

	public class TestDoubleDispatch
	{
		public static void Entry()
		{
			var bar = new Bar();
			var foo = new FooBar();
			IBar ibar = new FooBar();

			ConsolePrinter.Print(bar);
			ConsolePrinter.Print(foo);
			ConsolePrinter.Print(ibar);

			// prints Bar
			// prints FooBar
			// prints IBar
		}
	}
}

namespace DesignPatternsCommand
{
	//Receiver
	public class BankAccount
	{
		private int balance;
		private int overdraftLimit = -500;

		public void Deposit(int amount)
		{
			balance += amount;
			Console.WriteLine($"Deposited ${amount}, balance is now {balance}");
		}

		public bool Withdraw(int amount)
		{
			if (balance - amount >- overdraftLimit)
			{
				balance -= amount;
				Console.WriteLine($"Withdrew ${amount}, balance is now {balance}");
				return true;
			}

			return false;
		}

		public override string ToString()
		{
			return $"{nameof(balance)}: {balance}";
		}
	}


	public interface ICommand
	{
		void Call();
		void Undo();
	}

	public class BankAccountCommand : ICommand
	{
		private BankAccount account;
		private Action action;
		private int amount;
		private bool succeeded;

		public enum Action
		{
			Deposit, Withdraw
		}
		
		public BankAccountCommand(BankAccount account, Action action, int amount)
		{
			this.account = account ?? throw new ArgumentNullException(paramName: nameof(account));
			this.action = action;
			this.amount = amount;
		}

		public void Call()
		{
			switch (action)
			{
				case Action.Deposit:
					account.Deposit(amount);
					succeeded = true;
					break;
				case Action.Withdraw:
					succeeded = account.Withdraw(amount);
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		public void Undo()
		{
			if (!succeeded) return;
			switch (action)
			{
				case Action.Deposit:
					account.Withdraw(amount);
					break;
				case Action.Withdraw:
					account.Deposit(amount);
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}
	}

	// Calls the commands than undo them
	public class Demo
	{
	   public static void Entry()
		{
			//Invoker
			var ba = new BankAccount();
			var commands = new List<BankAccountCommand>
			{
				new BankAccountCommand(ba, BankAccountCommand.Action.Deposit, 100),
				new BankAccountCommand(ba, BankAccountCommand.Action.Withdraw, 1000)
			};

			Console.WriteLine(ba);

			foreach (var c in commands)
				c.Call();

			Console.WriteLine(ba);

			foreach (var c in Enumerable.Reverse(commands))
				c.Undo();

			Console.WriteLine(ba);
		}
	}
}

namespace DFS
{
	public class TestDFS
	{
		public static void Entry()
		{
			Graph g = new Graph(7, true);
			g.AddEdge(0, 1);
			g.AddEdge(0, 2);
			g.AddEdge(0, 3);
			g.AddEdge(1, 0);
			g.AddEdge(1, 5);
			g.AddEdge(2, 5);
			g.AddEdge(3, 0);
			g.AddEdge(3, 4);
			g.AddEdge(4, 6);
			g.AddEdge(5, 1);
			g.AddEdge(6, 5);

			Console.Write("Breadth First Traversal from vertex 2:\n");
			g.BreadthFirstSearch(2);
		}
	}
	class Graph
	{
		private int _V;
		private bool _directed;
		LinkedList<int>[] _adj;

		public Graph(int V, bool directed)
		{
			_adj = new LinkedList<int>[V];

			for (int i = 0; i < _adj.Length; i++)
			{
				_adj[i] = new LinkedList<int>();
			}

			_V = V;
			_directed = directed;
		}

		public void AddEdge(int v, int w)
		{
			_adj[v].AddLast(w);

			if (!_directed)
			{
				_adj[w].AddLast(v);
			}
		}

		public void BreadthFirstSearch(int s)
		{
			bool[] visited = new bool[_V];
			for (int i = 0; i < _V; i++)
				visited[i] = false;

			// Create a queue for BFS
			LinkedList<int> queue = new LinkedList<int>();

			visited[s] = true;
			queue.AddLast(s);

			while (queue.Any())
			{
				// Dequeue a vertex from queue and print it
				s = queue.First();
				Console.Write(s + " ");
				queue.RemoveFirst();

				LinkedList<int> list = _adj[s];

				foreach (var val in list)
				{
					if (!visited[val])
					{
						visited[val] = true;
						queue.AddLast(val);
					}
				}
			}
		}

	}
}

namespace BinarySearchTreeDeletion
{
	public class BinarySearchTree
	{
		/* Class containing left and right  
		child of current node and key value*/
		class Node
		{
			public int key;
			public Node left, right;

			public Node(int item)
			{
				key = item;
				left = right = null;
			}
		}

		// Root of BST  
		Node root;

		// Constructor  
		BinarySearchTree()
		{
			root = null;
		}

		// This method mainly calls deleteRec()  
		void deleteKey(int key)
		{
			root = deleteRec(root, key);
		}

		/* A recursive function to insert a new key in BST */
		Node deleteRec(Node root, int key)
		{
			/* Base Case: If the tree is empty */
			if (root == null) return root;

			/* Otherwise, recur down the tree */
			if (key < root.key)
				root.left = deleteRec(root.left, key);
			else if (key > root.key)
				root.right = deleteRec(root.right, key);

			// if key is same as root's key, then This is the node  
			// to be deleted  
			else
			{
				// node with only one child or no child  
				if (root.left == null)
					return root.right;
				else if (root.right == null)
					return root.left;

				// node with two children: Get the 
				// inorder successor (smallest  
				// in the right subtree)  
				root.key = minValue(root.right);

				// Delete the inorder successor  
				root.right = deleteRec(root.right, root.key);
			}
			return root;
		}

		int minValue(Node root)
		{
			int minv = root.key;
			while (root.left != null)
			{
				minv = root.left.key;
				root = root.left;
			}
			return minv;
		}

		// This method mainly calls insertRec()  
		void insert(int key)
		{
			root = insertRec(root, key);
		}

		/* A recursive function to insert a new key in BST */
		Node insertRec(Node root, int key)
		{

			/* If the tree is empty, return a new node */
			if (root == null)
			{
				root = new Node(key);
				return root;
			}

			/* Otherwise, recur down the tree */
			if (key < root.key)
				root.left = insertRec(root.left, key);
			else if (key > root.key)
				root.right = insertRec(root.right, key);

			/* return the (unchanged) node pointer */
			return root;
		}

		// This method mainly calls InorderRec()  
		void inorder()
		{
			inorderRec(root);
		}

		// A utility function to do inorder traversal of BST  
		void inorderRec(Node root)
		{
			if (root != null)
			{
				inorderRec(root.left);
				Console.Write(root.key + " ");
				inorderRec(root.right);
			}
		}

		// Driver code  
		public static void Entry()
		{
			BinarySearchTree tree = new BinarySearchTree();

			/* Let us create following BST  
				50  
			/ \  
			30 70  
			/ \ / \  
			20 40 60 80 */
			tree.insert(50);
			tree.insert(30);
			tree.insert(20);
			tree.insert(40);
			tree.insert(70);
			tree.insert(60);
			tree.insert(80);

			Console.WriteLine("Inorder traversal of the given tree");
			tree.inorder();

			Console.WriteLine("\nDelete 20");
			tree.deleteKey(20);
			Console.WriteLine("Inorder traversal of the modified tree");
			tree.inorder();

			Console.WriteLine("\nDelete 30");
			tree.deleteKey(30);
			Console.WriteLine("Inorder traversal of the modified tree");
			tree.inorder();

			Console.WriteLine("\nDelete 50");
			tree.deleteKey(50);
			Console.WriteLine("Inorder traversal of the modified tree");
			tree.inorder();
		}
	}

}