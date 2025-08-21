using System;

namespace ITI5
{
    public class Employee
    {
        public int Id;
        public string Name;
        public int Age;
        public double Salary;

        public Employee(int id, string name, int age, double salary)
        {
            Id = id;
            Name = name;
            Age = age;
            Salary = salary;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary}");
        }

        public virtual void Bonus() { }
    }

    public class HR : Employee
    {
        public string Department;

        public HR(int id, string name, int age, double salary, string department): base(id, name, age, salary)
        {
            Department = department;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"(HR) Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary}, Department: {Department}");
        }

        public override void Bonus()
        {
            double bonus = Salary * 0.1;
            Console.WriteLine($"HR {Name} got a bonus of {bonus} (10%)");
        }
    }

    public class Developer : Employee
    {
        public string Lang;

        public Developer(int id, string name, int age, double salary, string language): base(id, name, age, salary)
        {
            Lang = language;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"(Developer) Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary}, Language: {Lang}");
        }

        public override void Bonus()
        {
            double bonus = Salary * 0.2;
            Console.WriteLine($"Developer {Name} got a bonus of {bonus} (20%)");
        }
    }

    public class EmployeeManager
    {
        private Employee[] employees = new Employee[100];
        private int count = 0;

        private string roleType;

        public EmployeeManager(string role)
        {
            roleType = role;
        }

        public void Add()
        {
            Console.Write("Enter Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter Salary: ");
            double salary = double.Parse(Console.ReadLine());

            if (roleType == "HR")
            {
                Console.Write("Enter Department: ");
                string department = Console.ReadLine();
                employees[count] = new HR(id, name, age, salary, department);
            }
            else if (roleType == "Developer")
            {
                Console.Write("Enter Programming Language: ");
                string PL = Console.ReadLine();
                employees[count] = new Developer(id, name, age, salary, PL);
            }

            count++;
            Console.WriteLine($"{roleType} added successfully");
        }

        public void Edit()
        {
            Console.Write($"Enter {roleType} Id to edit: ");
            int editId = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (employees[i].Id == editId)
                {
                    found = true;
                    Console.Write("Enter new Name (leave empty to keep same): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(newName))
                        employees[i].Name = newName;

                    Console.Write("Enter new Age (leave empty to keep same): ");
                    string newAge = Console.ReadLine();
                    if (!string.IsNullOrEmpty(newAge))
                        employees[i].Age = int.Parse(newAge);

                    Console.Write("Enter new Salary (leave empty to keep same): ");
                    string newSalary = Console.ReadLine();
                    if (!string.IsNullOrEmpty(newSalary))
                        employees[i].Salary = double.Parse(newSalary);

                    if (employees[i] is HR hr)
                    {
                        Console.Write("Enter new Department (leave empty to keep same): ");
                        string newDept = Console.ReadLine();
                        if (!string.IsNullOrEmpty(newDept))
                            hr.Department = newDept;
                    }
                    else if (employees[i] is Developer dev)
                    {
                        Console.Write("Enter new Language (leave empty to keep same): ");
                        string newLang = Console.ReadLine();
                        if (!string.IsNullOrEmpty(newLang))
                            dev.Lang = newLang;
                    }

                    Console.WriteLine($"{roleType} updated successfully");
                    break;
                }
            }

            if (!found)
                Console.WriteLine($"{roleType} not found");
        }

        public void Delete()
        {
            Console.Write($"Enter {roleType} Id to delete: ");
            int deleteId = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (employees[i].Id == deleteId)
                {
                    found = true;
                    for (int j = i; j < count - 1; j++)
                    {
                        employees[j] = employees[j + 1];
                    }
                    employees[count - 1] = null;
                    count--;

                    Console.WriteLine($"{roleType} deleted successfully");
                    break;
                }
            }

            if (!found)
                Console.WriteLine($"{roleType} not found");
        }

        public void GetAll()
        {
            if (count == 0)
            {
                Console.WriteLine($"No {roleType}s found");
                return;
            }

            Console.WriteLine($"\nAll {roleType}s:");
            for (int i = 0; i < count; i++)
            {
                employees[i].DisplayInfo();
            }
        }

        public void GetById()
        {
            Console.Write($"Enter {roleType} Id: ");
            int searchId = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (employees[i].Id == searchId)
                {
                    employees[i].DisplayInfo();
                    found = true;
                    break;
                }
            }

            if (!found)
                Console.WriteLine($"{roleType} not found");
        }

        public void GiveBonus()
        {
            Console.Write($"Enter {roleType} Id to give bonus: ");
            int bonusId = int.Parse(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (employees[i].Id == bonusId)
                {
                    employees[i].Bonus();
                    found = true;
                    break;
                }
            }

            if (!found)
                Console.WriteLine($"{roleType} not found");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Choose Role =====");
                Console.WriteLine("1. HR");
                Console.WriteLine("2. Developer");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");
                string roleChoice = Console.ReadLine();

                string role = null;

                if (roleChoice == "1")
                    role = "HR";
                else if (roleChoice == "2")
                    role = "Developer";

                if (role == null)
                {
                    Console.WriteLine("Exiting... Goodbye!");
                    return;
                }

                EmployeeManager manager = new EmployeeManager(role);

                bool backToRoleMenu = false;
                while (!backToRoleMenu)
                {
                    Console.WriteLine($"\n===== {role} Menu =====");
                    Console.WriteLine($"1. Add New {role}");
                    Console.WriteLine($"2. Edit {role}");
                    Console.WriteLine($"3. Delete {role}");
                    Console.WriteLine($"4. Get All {role}s");
                    Console.WriteLine($"5. Get {role} By Id");
                    Console.WriteLine($"6. Give Bonus to {role}");
                    Console.WriteLine("7. Back to Role Menu");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            manager.Add();
                            break;
                        case "2":
                            manager.Edit();
                            break;
                        case "3":
                            manager.Delete();
                            break;
                        case "4":
                            manager.GetAll();
                            break;
                        case "5":
                            manager.GetById();
                            break;
                        case "6":
                            manager.GiveBonus();
                            break;
                        case "7":
                            backToRoleMenu = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice! Please try again");
                            break;
                    }
                }
            }
        }
    }
}
