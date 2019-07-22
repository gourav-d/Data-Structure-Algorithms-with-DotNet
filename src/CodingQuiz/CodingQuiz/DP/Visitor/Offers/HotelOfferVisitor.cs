using System;
using System.Collections.Generic;
using System.Text;
using CodingQuiz.DP.Visitor.CreditCard;

namespace CodingQuiz.DP.Visitor.Offers
{
	public class HotelOfferVisitor : IOfferVisitor
	{
		public void VisitBronzeCreditCard(BronzeCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Bronze card buying Hotel");
		}

		public void VisitGoldCreditCard(GoldCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Gold card buying Hotel");
		}

		public void VisitSilverCreditCard(SilverCard bronzeCard)
		{
			Console.WriteLine("We are computing the cashback for a Silver card buying Hotel");
		}
	}
}
