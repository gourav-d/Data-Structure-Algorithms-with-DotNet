namespace CodingQuiz.DP.Decorator.PizzaSample
{
	public interface IPizza
    {
        string GetPizzaType();
        int Price();
    }

    public class Pizza : IPizza
    {
        public string GetPizzaType()
        {
            return "This is the Pizza.";
        }

        public int Price()
        {
            return 100;
        }
    }

    public class PizzaDecorator : IPizza
    {
        private IPizza _pizza;

        public PizzaDecorator(IPizza pizza)
        {
            _pizza = pizza;
        }
        public virtual string GetPizzaType()
        {
            return _pizza.GetPizzaType();
        }

        public virtual int Price()
        {
            return _pizza.Price();
        }
    }

    public class CheesePizza : PizzaDecorator
    {
        public CheesePizza(IPizza pizza) : base(pizza)
        {

        }

        public override string GetPizzaType()
        {
            string pizzaType = base.GetPizzaType();
            return $"{pizzaType} \r\n with extra Cheese!";
        }

        public override int Price()
        {
            int cheesePrice = 20;
            return base.Price() + cheesePrice;
        }
    }

    public class OnionPizza : PizzaDecorator
    {
        public OnionPizza(IPizza pizza) : base(pizza)
        {

        }

        public override string GetPizzaType()
        {
            string pizzaType = base.GetPizzaType();
            return $"{pizzaType} \r\n with extra Onion!";
        }

        public override int Price()
        {
            int OnionPrice = 10;
            return base.Price() + OnionPrice;
        }
    }

    public class TomatoPizza : PizzaDecorator
    {
        public TomatoPizza(IPizza pizza) : base(pizza)
        {

        }

        public override string GetPizzaType()
        {
            string pizzaType = base.GetPizzaType();
            return $"{pizzaType} \r\n with extra Tomato!";
        }

        public override int Price()
        {
            int TomatoPrice = 5;
            return base.Price() + TomatoPrice;
        }
    }
}
