using CarStuff;
class Program
{
    static void Main()
    {
        Console.WriteLine("What's your favorite car Model?");
        string answer = Console.ReadLine() ?? "";
        Car car1 = new Car(answer);

        car1.Accelerate();
        CarUtilities.DisplayCar(car1);

        car1.Accelerate();
        CarUtilities.DisplayCar(car1);

        car1.Brake();
        CarUtilities.DisplayCar(car1);
    }
}