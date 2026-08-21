using System;

namespace Tuple
{
    class MainApp
    {
        static void Main(string[] args)
        {
            var a = ("슈퍼맨", 9999);

            var b = (Name: "박상현", Age: 17);

            var (name, age) = b;
            // (var name, var age) = b;

            var (name2, age2) = ("박문수", 34);

            b = a;
        }
    }
}