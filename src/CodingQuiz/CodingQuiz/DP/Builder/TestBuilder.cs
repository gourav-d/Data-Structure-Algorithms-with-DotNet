using CodingQuiz.DP.Builder.Lab1;
using System;

namespace CodingQuiz.DP.Builder
{
	[EntryClass("Builder")]
    internal class TestBuilder
	{
        [EntryMethod]
        public static void BuilderEntry()
		{
            var vehicleCreator = new VehicleCreator(new HeroBuilder());
            vehicleCreator.CreateVehicle();
            var vehicle = vehicleCreator.GetVehicle();
            vehicle.ShowInfo();

            Console.WriteLine("---------------------------------------------");

            vehicleCreator = new VehicleCreator(new HondaBuilder());
            vehicleCreator.CreateVehicle();
            vehicle = vehicleCreator.GetVehicle();
            vehicle.ShowInfo();
        }
	}
}
