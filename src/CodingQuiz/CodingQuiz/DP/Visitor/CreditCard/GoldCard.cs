using CodingQuiz.DP.Visitor.Offers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DP.Visitor.CreditCard
{
	public class GoldCard : ICreditCard
	{
		public void Accept(IOfferVisitor v)
		{
			v.VisitGoldCreditCard(this);
		}

		public string GetName()
		{
			return "Gold"; 
		}  
	}
}
