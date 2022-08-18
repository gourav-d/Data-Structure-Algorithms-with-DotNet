using System;
using System.Collections.Generic;

namespace CodingQuiz.Quiz.Array
{
	[EntryClass("PairSum")]
	public class PairSum
	{
		[EntryMethod]
		public static void Entry()
		{
			PairSum ps = new PairSum();
			ps.PairSumCheck(new int[] { 1, 3, 2, 2 }, 4);
		}
		void PairSumCheck(int[] arr,
					   int sum)
		{
			HashSet<int> s = new HashSet<int>();
			for (int i = 0; i < arr.Length; ++i)
			{
				int temp = sum - arr[i];

				// checking for condition 
				if (s.Contains(temp))
				{
					Console.Write("Pair with given sum " +
								  sum + " is (" + arr[i] +
									   ", " + temp + ")");
				}
				s.Add(arr[i]);
			}
		}
	}
}
