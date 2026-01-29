using System;
using System.Collections.Generic;
using System.Text;

namespace CarStuff
{
    public class CarUtilities
    {
        public static void DisplayCar(Car car)
        {
            Console.WriteLine($"Car Model: {car.Model}\nCurrent speed: {car.Speed.ToString()}\n");
        }
    }
}
