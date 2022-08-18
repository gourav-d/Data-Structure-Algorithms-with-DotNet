using CodingQuiz.Utility;

namespace CodingQuiz.DS.Sorting.Quick
{
	public class QuickSort
	{
		public static void Entry()
		{
			//int[] data = { 51, 95, 66, 72, 42, 38, 39, 41, 15 };
			int[] data = { 100, 200, 50, 201, 60 };


			QuickSort quickSort = new QuickSort();
			quickSort.Quick_Sort(data, 1, data.Length -1);
		}
		private void Quick_Sort(int[] arr, int left, int right)
		{
			if (left < right)
			{
				int pivot = Partition(arr, left, right);

				if (pivot > 1)
				{
					Quick_Sort(arr, left, pivot - 1);
				}
				 if (pivot + 1 < right)
				{
					Quick_Sort(arr, pivot + 1, right);
				}
			}

		}

		private int Partition(int[] arr, int left, int right)
		{
			//We are always making first item in the main array or sub-array
			int pivot = arr[left];

			while (true)
			{
				while (arr[left] < pivot)
				{
					left++;
				}

				while (arr[right] > pivot)
				{
					right--;
				}

				if (left < right)
				{
					if (arr[left] == arr[right]) return right;


					Common.WriteToConsole(arr);
					System.Console.WriteLine("\n");
					int temp = arr[left];
					arr[left] = arr[right];
					arr[right] = temp;
					
				}
				else
				{
					Common.WriteToConsole(arr);
					System.Console.WriteLine("\n");
					return right;
				}
			}
		}
	}
}
