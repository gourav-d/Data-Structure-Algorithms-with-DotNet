using CodingQuiz.DP.Visitor.CreditCard;
using System;

namespace CodingQuiz.DP.Visitor.Offers
{
	public class GasOfferVisitor : IOfferVisitor
	{
		public void VisitBronzeCreditCard(BronzeCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Bronze card buying Gas");
		}

		public void VisitGoldCreditCard(GoldCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Gold card buying Gas");
		}

		public void VisitSilverCreditCard(SilverCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Silver card buying Gas");
		}
	}
}
