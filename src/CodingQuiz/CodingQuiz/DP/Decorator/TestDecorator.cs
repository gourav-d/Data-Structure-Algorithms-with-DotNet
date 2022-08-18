using CodingQuiz.DP.Decorator.PizzaSample;

namespace CodingQuiz.DP.Decorator
{
	[EntryClass("Decorator")]
	class TestDecorator
	{
		[EntryMethod]
		public static void DecoratorEntry()
		{
			IPizza pizza = new Pizza();
			CheesePizza cheesePizza = new CheesePizza(pizza);
			OnionPizza onionPizza = new OnionPizza(cheesePizza);
			TomatoPizza tomatoPizza = new TomatoPizza(onionPizza);
			System.Console.WriteLine(tomatoPizza.GetPizzaType());
			System.Console.WriteLine(tomatoPizza.Price());
		}
	}
}
