using CodingQuiz.DP.Visitor.Offers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingQuiz.DP.Visitor.CreditCard
{
	public interface ICreditCard
	{
		string GetName();
		void Accept(IOfferVisitor v);
	}
}
