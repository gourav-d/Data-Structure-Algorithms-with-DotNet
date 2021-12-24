using CodingQuiz.DP.Decorator.PizzaSample;

namespace CodingQuiz.DP.Decorator
{
	class TestDecorator
	{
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
