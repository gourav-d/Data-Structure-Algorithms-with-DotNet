namespace CodingQuiz.DS.Hashing.Lab1
{
	internal class LinearProbing
	{
		public static void Execute()
		{
			HashingLinearProbing.LinearProbing linearProbing = new HashingLinearProbing.LinearProbing();
			linearProbing.Execute();
		}
	}
}

namespace CodingQuiz.DS.Hashing.Lab1.HashingLinearProbing
{
	internal class LinearProbing 
	{
		int[] arr = new int[5];

		private void Init()
		{
			for (int i = 0; i < arr.Length; i++)
			{
				arr[i] = -1;
			}
		}

		private void Add(int value)
		{
			System.Console.WriteLine($"Adding new value: {value}");
			int index = value % arr.Length;

			if (arr[index] == -1)
			{
				arr[index] = value;
			}
			else
			{
				//Collision occur
				int startingIndex = index;
				index = (index + 1) % arr.Length;
				

				while (index != startingIndex)
				{
					if (arr[index] == -1)
					{
						arr[index] = value;
						return;
					}

					index = (index + 1) % arr.Length;
				}

				System.Console.WriteLine("Array is full.");
			}
		}

		private void Delete(int value)
		{
			System.Console.WriteLine($"Delete: {value}");
			int index = value % arr.Length;

			if (arr[index] == value)
			{
				arr[index] = -1;
			}
			else
			{
				int startingIndex = index;
				index = (index + 1) % arr.Length;

				while (startingIndex != index)
				{
					if (arr[index] == value)
					{
						arr[index] = -1;
						return;
					}

					index = (index + 1) % arr.Length;
				}

				System.Console.WriteLine($"Element {value} is not found.");
			}
		}

		private void Find(int value)
		{
			int index = value % arr.Length;

			if (arr[index] == value)
			{
				System.Console.WriteLine($"{value} is found at index {index}");
			}
			else
			{
				int startingIndex = index;
				index = (index + 1) % arr.Length;

				while (startingIndex != index)
				{
					if (arr[index] == value)
					{
						System.Console.WriteLine($"{value} is found at index {index}");
						return;
					}

					index = (index + 1) % arr.Length;
				}

				System.Console.WriteLine($"{value} is not found in the array");
			}
		}


		private void Print()
		{
			System.Console.WriteLine(string.Join(", ", arr));
		}

		public void Execute()
		{
			System.Console.WriteLine("\n Linear Probing with Collision:");
			Init();
			Add(10); //4 % 5 = 4
			Add(11);
			Add(12);
			Add(13);
			Add(14);
			Add(16);
			Print();

			System.Console.WriteLine("\n Linear Probing without Collision:");
			Init();
			Add(4); //4 % 5 = 4
			Add(5);
			Add(6);
			Add(10);
			Add(15);
			Add(20);
			Print();

			Find(6);
			Find(5);
			Find(15);
			Find(20);

			Delete(6);
			Delete(5);
			Delete(15);
			Delete(20);
			Print();


		}
	}
}