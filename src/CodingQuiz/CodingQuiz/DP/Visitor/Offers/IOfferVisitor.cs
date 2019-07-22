using CodingQuiz.DP.Visitor.CreditCard;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DP.Visitor.Offers
{
	public interface IOfferVisitor
	{
		void VisitBronzeCreditCard(BronzeCard bronzeCard);
		void VisitGoldCreditCard(GoldCard bronzeCard);
		void VisitSilverCreditCard(SilverCard bronzeCard);
	}
}
