using System;

namespace RequiredProperty.cs {
    class Birthdayinfo {
        public required string name {get; set; }
        public required DateTime birthday {get; init;}

        public int age {
            get {
                int age = DateTime.Now.Year - birthday.Year;
                if (DateTime.Now < birthday.AddYears(age)) age--;
                return age;
            }
        }
    }

    class MainApp {
        static void Main(string[] args) {
            Birthdayinfo birthdayInfo = new Birthdayinfo {
                name = "jenny", birthday = new DateTime(1999,01,01)
            };

            Console.WriteLine("Name : {0}", birthdayInfo.name);
            Console.WriteLine("Birthday : {0}", birthdayInfo.birthday.ToShortDateString());
            Console.WriteLine("Age : {0}", birthdayInfo.age);
        }
    }
}