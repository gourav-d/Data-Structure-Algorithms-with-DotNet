using CodingQuiz.DP.Visitor.CreditCard;
using CodingQuiz.DP.Visitor.Offers;

namespace CodingQuiz.DP.Visitor
{
	[EntryClass("Visitor")]
	public class TestVisitorSample
	{
		[EntryMethod]
		public static void VisitorEntry()
		{
			//Visit Gas Station
			IOfferVisitor gasVisitor = new GasOfferVisitor();

			//Visit Hotel
			IOfferVisitor hotelVisitor = new HotelOfferVisitor();

			ICreditCard goldCard = new GoldCard();
			ICreditCard silverCard = new SilverCard();
			ICreditCard bronzeCard = new BronzeCard();

			goldCard.Accept(gasVisitor);
			

		}
	}
}
