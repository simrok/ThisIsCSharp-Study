using DefaultImplementation;
using System;

namespace DefaultImplementation
{
    interface ILogger
    {
        void WriteLog(string message);

        void WriteError(string error)   // 기본 구현 메소드
        {
            WriteLog($"Error: {error}"); // WriteError는 인터페이스 자체에 이미 구현이 있어서,
                                         // 구현 클래스가 별도로 구현하지 않으면
                                         // 인터페이스의 기본 구현을 그대로 물려받아 사용하게 됩니다.
        }
    }

    class ConsoleLogger : ILogger
    {
        public void WriteLog(string message)
        {
            Console.WriteLine($"{DateTime.Now.ToLocalTime()}, {message}");
        }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
        ILogger logger = new ConsoleLogger();
        logger.WriteLog("System Up");
        logger.WriteError("System Fail");

        ConsoleLogger clogger = new ConsoleLogger();
        clogger.WriteLog("System Up");  // 가능
        // clogger.WriteError("System Fail"); // 컴파일 에러
        }
    }

}