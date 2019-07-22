using CodingQuiz.DP.Visitor.Offers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DP.Visitor.CreditCard
{
	public class SilverCard : ICreditCard
	{
		public void Accept(IOfferVisitor v)
		{
			v.VisitSilverCreditCard(this);
		}

		public string GetName()
		{
			return "Silver";
		}
	}
}
