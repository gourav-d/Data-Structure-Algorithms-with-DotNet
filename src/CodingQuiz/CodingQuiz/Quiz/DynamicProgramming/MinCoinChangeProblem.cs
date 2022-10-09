using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingQuiz.Quiz.DynamicProgramming.MinCoinChangeProblem
{
	internal class MInCoinChangeProblem
	{
		public void Execute()
		{
			int n = 18;
			int[] a = {7, 5, 1 };

			int ans = MinCoins(n, a);
			Console.WriteLine(ans);
		}

		public int MinCoins(int n, int[] a)
		{ 
			if(n == 0)
				return 0;

			int ans = Int16.MaxValue;

			for (int i = 0; i < a.Length; i++)
			{
				if (n - a[i] >= 0)
				{
					int subAns = MinCoins(n - a[i], a);

					if (subAns != Int16.MaxValue &&  subAns + 1 < ans)
					{ 
						ans = subAns + 1;
					}
				}
			}

			return ans;
		}

		public int MinCoinsWithMemorization(int n, int[] a)
		{
			if (n == 0)
				return 0;

			int ans = Int16.MaxValue;

			for (int i = 0; i < a.Length; i++)
			{
				if (n - a[i] >= 0)
				{
					int subAns = MinCoins(n - a[i], a);

					if (subAns != Int16.MaxValue && subAns + 1 < ans)
					{
						ans = subAns + 1;
					}
				}
			}

			return ans;
		}
	}
}

namespace CodingQuiz.Quiz.DynamicProgramming.MinCoinChangeProblemWithMemorization
{
	//internal class MInCoinChangeProblem
	//{
	//	public void Execute()
	//	{
	//		int n = 18;
	//		int[] a = { 7, 5, 1 };

	//		int ans = MinCoinsWithMemorization(n, a);
	//		Console.WriteLine(ans);
	//	}

	//	public int MinCoinsWithMemorization(int n, int[] a)
	//	{
	//		if (n == 0)
	//			return 0;

	//		int ans = Int16.MaxValue;

	//		for (int i = 0; i < a.Length; i++)
	//		{
	//			if (n - a[i] >= 0)
	//			{
	//				int subAns = MinCoinsWithMemorization(n - a[i], a);

	//				if (subAns != Int16.MaxValue && subAns + 1 < ans)
	//				{
	//					ans = subAns + 1;
	//				}
	//			}
	//		}

	//		return ans;
	//	}
	//}
}
