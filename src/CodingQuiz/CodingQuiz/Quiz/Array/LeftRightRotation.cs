using System;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("LeftRightRotation")]
	public class LeftRightRotation
	{
		[EntryMethod]
		public static void Entry()
		{
			Console.WriteLine("Right Rotation");
			int[] arr = new int[] { 1, 2, 3, 4, 5 };
			int rotation = 5;
			RightRotation(arr, rotation);

			Console.WriteLine("\nLeft Rotation");
			int[] arr2 = new int[] { 1, 2, 3, 4, 5 };
			LeftRotation(arr2, rotation);
		}

		public static void RightRotation(int[] arr, int rotation)
		{
			Console.WriteLine("Rotation: " + rotation);
			foreach (var item in arr)
			{
				Console.Write(item + " ");
			}


			for (int i = 1; i <= rotation; i++)
			{
				RightRotate(arr);
			}

			Console.WriteLine();
			foreach (var item in arr)
			{
				Console.Write(item + " ");
			}
		}

		public static int[] RightRotate(int[] arr)
		{
			int temp = arr[arr.Length - 1];

			for (int i = arr.Length - 1; i > 0; i--)
			{
				arr[i] = arr[i - 1];
			}

			arr[0] = temp;
			return arr;
		}

		public static void LeftRotation(int[] arr, int rotation)
		{
			for (int i = 1; i <= rotation; i++)
			{
				LeftRotate(arr);
			}

			foreach (var item in arr)
			{
				Console.Write(item + " ");
			}
		}

		public static int[] LeftRotate(int[] arr)
		{
			int temp = arr[0];

			for (int i = 0; i < arr.Length - 1; i++)
			{
				arr[i] = arr[i + 1];
			}


			arr[arr.Length - 1] = temp;
			return arr;
		}
	}
}
