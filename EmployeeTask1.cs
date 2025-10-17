using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    public struct Date {  public int year; public int month; public int day; 
        Date(int year, int month, int day)
        {
            this.year = year;   
            this.month = month;
               this.day = day;
        }
        public override string ToString()
        {
            return $"{year:D2}/{month:D2}/{day}";
        }
    }

    public enum Gender { M=0 , F=1}


    public enum SecPriv :byte
    {
        Guest = 1,
        Developer = 2,
        Secretary = 4,
        DBA = 8
    }

    public struct Employee
    {
     public int ID;
     public SecPriv secLevel;
     public Date HireDate;
     public Gender Gender;
        public decimal Salary;

        public Employee(int id, Gender gender, decimal salary, SecPriv privileges, Date hireDate)
        {
            ID = id;
            Gender = gender;
            Salary = salary;
            secLevel = privileges;
            HireDate = hireDate;
        }
        public override string ToString()
        {
            return $"ID: {ID}, Gender: {Gender}, Salary: {String.Format("{0:C}", Salary)}, " +
                   $"Privileges: {secLevel}, Hire Date: {HireDate}";
        }

        


    };

   internal  class EmployeeSTask 
    {
      


        public static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Employee {i + 1} Data:");

                int id;
                while (true)
                {
                    Console.Write("Enter ID: ");
                    if (int.TryParse(Console.ReadLine(), out id)) break;
                    Console.WriteLine("Invalid ID. Try again.");
                }
                Gender gender;
                while (true)
                {
                    Console.Write("Enter Gender (M/F): ");
                    string input = Console.ReadLine();
                    if (Enum.TryParse(input, true, out gender)) break;
                    Console.WriteLine("Invalid Gender. Try again.");
                }
                decimal salary;
                while (true)
                {
                    Console.Write("Enter Salary: ");
                    if (decimal.TryParse(Console.ReadLine(), out salary)) break;
                    Console.WriteLine("Invalid Salary. Try again.");
                }



                SecPriv privs = 0;
                Console.Write("Enter Security Privileges (comma separated => DBA,Developer ): ");
                string[] prevInputs = Console.ReadLine().Split(",");

                foreach (var p in prevInputs )
                {
                    string input = p.Trim().ToLower();

                    if (input == "guest")
                        privs |= SecPriv.Guest;
                    else if (input == "developer")
                        privs |= SecPriv.Developer;
                    else if (input == "secretary")
                        privs |= SecPriv.Secretary;
                    else if (input == "dba")
                        privs |= SecPriv.DBA;
                    else
                        Console.WriteLine($"Invalid privilege: {p}");
                }


                Date Hd;
                Console.Write("Enter Hire Date (day month year): ");
                string[] Hdate = Console.ReadLine().Split("/");
                Hd.year =int.Parse(Hdate[0]);
                Hd.month=int.Parse(Hdate[1]);
                Hd.day = int.Parse(Hdate[2]);


                EmpArr[i] = new Employee(id, gender, salary, privs, Hd);
                EmpArr[i].ToString();

            }

            Employee[] SortedArr = new Employee[EmpArr.Length];
            for (int i = 0; i < EmpArr.Length; i++)
                SortedArr[i] = EmpArr[i]; // copy

            //  SortedArr
            for (int i = 0; i < SortedArr.Length - 1; i++)
            {
                for (int j = i + 1; j < SortedArr.Length; j++)
                {
                    if (SortedArr[i].HireDate.year > SortedArr[j].HireDate.year ||
                       (SortedArr[i].HireDate.year == SortedArr[j].HireDate.year && SortedArr[i].HireDate.month > SortedArr[j].HireDate.month) ||
                       (SortedArr[i].HireDate.year == SortedArr[j].HireDate.year && SortedArr[i].HireDate.month == SortedArr[j].HireDate.month && SortedArr[i].HireDate.day > SortedArr[j].HireDate.day))
                    {
                        // Swap
                        Employee temp = SortedArr[i];
                        SortedArr[i] = SortedArr[j];
                        SortedArr[j] = temp;
                    }
                }
            }

            // عرض المصفوفة الأصلية (قبل الترتيب)
            Console.WriteLine("==== Employees Before Sorting ====");
            for (int i = 0; i < EmpArr.Length; i++)
            {
                Console.WriteLine(EmpArr[i].ToString());
            }

            // عرض المصفوفة المرتبة
            Console.WriteLine("\n==== Employees After Sorting ====");
            for (int i = 0; i < SortedArr.Length; i++)
            {
                Console.WriteLine(SortedArr[i].ToString());
            }

        }
    }
   
}
