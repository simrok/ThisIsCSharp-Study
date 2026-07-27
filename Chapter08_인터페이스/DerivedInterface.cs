using System;

namespace DerivedInterface
{
    interface ILogger
    {
        void WriteLog(string message);
    }

    interface IFormattableLogger : ILogger  // 인터페이스를 상속하는 인터페이스
    {
        void WriteLog(string format, params Object[] args);
    }

    class ConsoleLogger2 : IFormattableLogger   // 인터페이스를 상속
    {
        public void WriteLog(string message)    // ILogger와 IFommatableLogger의 메소드 모두 구현 해야 함
        {
            Console.WriteLine("{0} {1}", DateTime.Now.ToLocalTime(), message);
        }

        public void WriteLog(string format, params Object[] args)   // params => 인수 여러 개
        {
            String message = String.Format(format, args);   // 서식 문자열(format string)에 값을 끼워 넣어
                                                            // 하나의 문자열을 만들어 주는 메서드

            Console.WriteLine("{0} {1}", DateTime.Now.ToLocalTime(), message);
        }
    }

    class MainApp
    {
        static void Main(string[] args)
        {
            IFormattableLogger logger = new ConsoleLogger2();
            logger.WriteLog("The World is mine");
            logger.WriteLog("{0} + {1} = {2}", 1, 2, 3); // format, 인수가 여러 개(params Object[] args)
                                                         // format = "{0} + {1} = {2}"
                                                         // args = [1, 2, 3]
                                                         // 가 전달됨
        }
    }
}
