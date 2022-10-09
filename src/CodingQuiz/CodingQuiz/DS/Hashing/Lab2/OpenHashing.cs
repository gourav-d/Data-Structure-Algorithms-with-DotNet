namespace CodingQuiz.DS.Hashing.Lab2
{
	/// <summary>
	/// Open Hashing or Separate Chaining
	/// </summary>
	internal class OpenHashing
	{
		public static void Execute()
		{
			System.Console.WriteLine("================================================");
			System.Console.WriteLine("Open Hashing or Separate Chaining");
			OpenHashingProblem.OpenHashing openHashing = new OpenHashingProblem.OpenHashing();
			openHashing.Execute();
		}
	}
}

namespace CodingQuiz.DS.Hashing.Lab2.OpenHashingProblem
{
	internal class OpenHashing
	{
		Node[] arr = new Node[5];

		private void Inti()
		{
			for (int i = 0; i < arr.Length; i++)
			{
				arr[i] = null;
			}	
		}

		private void Add(int data)
		{
			int index = data % arr.Length;

			if (arr[index] == null)
			{
				arr[index] = new Node();
				arr[index].Next = new Node { Data = data };
			}
			else
			{
				Node temp = arr[index];
				
				while (temp != null)
				{
					temp = temp.Next;
					if (temp.Next == null)
					{ 
						temp.Next = new Node { Data = data };
						return;
					}					
				}
			}
		}

		public void Print()
		{

			for (int i = 0; i < arr.Length; i++)
			{
				System.Console.Write($"\nIndex {i}: ");

				if (arr[i] != null)
				{
					Node temp = arr[i];

					while (temp != null)
					{
						if (temp.Next != null)
						{
							System.Console.Write($" {temp.Next.Data}");
						}
						temp = temp.Next;
					}
				}
			}
		}

		private void Find(int data)
		{
			int index = data % arr.Length;

			if (arr[index] == null)
			{
				System.Console.WriteLine($"\n{data} is not found");
				return;
			}
			else
			{
				Node temp = arr[index];
				bool found = false;

				while (temp != null)
				{
					if (temp.Next != null && temp.Next.Data == data)
					{
						found = true;
						System.Console.WriteLine($"\n{data} is found at Index {index}");
						return;
					}

					temp = temp.Next;
				}

				if (found == false)
				{
					System.Console.WriteLine($"\n{data} is not found");
				}
			}
		}

		private void Delete(int data)
		{
			int index = data % arr.Length;

			if (arr[index] == null)
			{
				System.Console.WriteLine($"\nUnable to delete {data} because it is not found");
				return;
			}
			else
			{
				Node temp = arr[index];
				bool found = false;

				while (temp != null)
				{
					if (temp.Next != null && temp.Next.Data == data)
					{
						if (temp.Next.Next == null)
						{
							temp.Next = null;
						}
						else
						{
							temp.Next = temp.Next.Next;
						}
						System.Console.WriteLine($"\nData {data} deleted at index {index}");
						return;
					}

					temp = temp.Next;
				}

				if (found == false)
				{
					System.Console.WriteLine($"\nUnable to delete {data} because it is not found");
				}
			}
		}

		public void Execute()
		{
			Inti();
			Add(1);
			Add(2);
			Add(3);
			Add(4);
			Add(5);
			Add(10);
			Add(20);
			Add(30);
			Add(40);
			Add(50);
			Print();
			Find(50);
			Find(4);
			Find(30);
			Find(60);
			Print();
			Delete(50);
			Print();
			Delete(4);
			Print();
			Delete(30);
			Print();
			Delete(60);
			Print();

		}
	}

	internal class Node
	{
		public int Data;
		public Node Next;
	}
}
