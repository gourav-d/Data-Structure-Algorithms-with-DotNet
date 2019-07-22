using CodingQuiz.DP.Visitor.Offers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DP.Visitor.CreditCard
{
	public class BronzeCard : ICreditCard
	{
		public void Accept(IOfferVisitor v)
		{
			v.VisitBronzeCreditCard(this);
		}

		public string GetName()
		{
			return "Bronze";
		}
	}
}
