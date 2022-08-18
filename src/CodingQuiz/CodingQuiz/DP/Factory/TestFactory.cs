using CodingQuiz.DP.Factory.VehicleExample;
using System;

namespace CodingQuiz.DP.Factory
{
	[EntryClass("Factory")]
	internal class TestFactory
	{
		[EntryMethod]
		public static void FactoryEntry()
		{
			Console.WriteLine("Enter a number of wheels between 1 and 12 to build a vehicle and press enter");

			var wheels = Console.ReadLine();
			var vehicle = VehicleFactory.Build(Convert.ToInt32(wheels));
			Console.WriteLine($" You built a {vehicle.GetType().Name}");
			Console.Read();
		}
	}
}
