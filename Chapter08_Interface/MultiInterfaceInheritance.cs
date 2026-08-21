using System;

namespace MultiInterfaceInheritance
{
    interface IRunnable
    {
        void Run();
    }

    interface IFlyable
    {
        void Fly();
    }

    class FlyingCar : IRunnable, IFlyable   // 인터페이스 다중 상속
    {
        public void Run()
        {
            Console.WriteLine("Run! RUn!");
        }
        public void Fly()
        {
            Console.WriteLine("Fly! Fly!");
        }
    }

    class MainApp
    {
        static void Main(string[] args)
        {
            FlyingCar car = new FlyingCar();
            car.Run();
            car.Fly();

            IRunnable runnable = car as IRunnable;  // FlyingCar 타입인 car을 IRunnable 타입으로 캐스팅
            // 간단한 표현: IRunnable runnable = car;
            // as: 형 변환 시도하고 실패하면 null 반환하는 연산자
            // IRunnable runnavle = (IRunnable)car;의 의미와 같음(하지만 이렇게 캐스팅하면 예외 발생)
            // 따라서 as 연산자를 사용하여 (IRunnable) 캐스팅을 함
            runnable.Run(); // Run! Run! 출력

            IFlyable flyable = car as IFlyable;
            if (flyable != null)
            {
                flyable.Fly();      // Fly! Fly! 출력
            }
            
        }
    }
}