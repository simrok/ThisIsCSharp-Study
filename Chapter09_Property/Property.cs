using System;

namespace Property
{
    class BirthdayInfo
    {
        private string name;
        private DateTime birthday;

        public string Name
        {
            get { return name; }
            set { name = value; }   // set 접근자는 반환값이 없는 void => 값을 return 하면 안됨
        }

        public DateTime Birthday
        {
            get { return birthday; }
            set { birthday = value; }
        }

        public int Age
        {
            get 
            { 
                // return new DateTime(DateTime.Now.Subtract(birthday).Ticks).Year; 
                int age = DateTime.Now.Year - birthday.Year;
                if (DateTime.Now < birthday.AddYears(age)) age--;   // AddYears(35)는 원래 날짜에 +35년
                return age;
            }
        }
    }

    class MainApp
    {
        static void Main(string[] args)
        {
            BirthdayInfo birth = new BirthdayInfo();
            birth.Name = "서현";
            birth.Birthday = new DateTime(1991, 6, 28);

            Console.WriteLine($"Name: {birth.Name}");
            Console.WriteLine($"birthday: {birth.Birthday.ToShortDateString()}");   // birthday: 1991-06-28
            Console.WriteLine($"Age: {birth.Age}");           
        }
    }
}