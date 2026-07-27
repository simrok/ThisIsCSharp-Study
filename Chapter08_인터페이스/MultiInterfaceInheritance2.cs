using System;

namespace MultiInterfafce2
{
    interface IFlyable
    {
        public void Fly();
    }

    interface IRunnable
    {
        public void Run();
    }

    class Plane : IFlyable 
    {
        public void Fly()
        {
            Console.WriteLine("Fly!");
        }
    }

    class Car : IRunnable
    {
        public void Run()
        {
            Console.WriteLine("Run!");
        }
    }
    
    class FlyingCar : IFlyable, IRunnable
    {
        public void Fly()
        {
            Console.WriteLine("FlyFly");
        }

        public void Run()
        {
            Console.WriteLine("RunRun");
        }
    }

    class MainApp
    {
        static void Main(string[] args)
        {
            Plane plane = new Plane();
            plane.Fly();

            Car car = new Car();
            car.Run();

            FlyingCar flying = new FlyingCar();
            flying.Fly();
            flying.Run();

            IFlyable flyable = flying as IFlyable;
            flyable.Fly();

            IRunnable runnable = flying as IRunnable;
            runnable.Run();
        }
    }
}