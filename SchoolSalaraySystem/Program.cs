namespace SchoolSalaraySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Welcome to your school's application!");

            int bSalary = 25000;
            bool isRunning = true;
            List<Employee> employees = new List<Employee>();


            while (isRunning)
            {
                Console.WriteLine("Options: ");
                Console.WriteLine("[1]. Adding an employee.");
                Console.WriteLine("[2]. Viewing employees.");
                Console.WriteLine("[3]. Exiting the program.");
                int option = int.Parse(Console.ReadLine());

                if (option == 1)
                {

                    Console.WriteLine("Enter employee name: ");
                    string u = Console.ReadLine();


                    if (string.IsNullOrWhiteSpace(u))
                    {
                        Console.WriteLine("Please enter a valid name.");
                        continue;
                    }

                    Console.WriteLine("Enter role (e.g. senior): ");
                    string role = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(role))
                    {
                        Console.WriteLine("Invalid option. Type a valid role or 'exit'.");
                        string input = Console.ReadLine() ?? "";
                        if (input.ToLower() == "exit")
                        {
                            Console.WriteLine("Goodbye!");
                            return;
                        }
                        else
                        {
                            continue;

                        }

                    }

                    role = role.ToLower();

                    int salary = bSalary;

                    if (role == "senior")
                    {
                        salary += 3000;

                    }
                    else if (role == "junior")
                    {
                        salary = bSalary;

                    }
                    else
                    {
                        Console.WriteLine("Type either 'Senior' or 'Junior'");
                        continue;
                    }



                    Console.WriteLine($"Salary for {u}: {salary}.");
                    Employee employee = new Employee(u, role, salary);
                    employees.Add(employee);
                }

                else if (option == 2)
                {

                    for (int i = 0; i < employees.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {employees[i]}");

                    }

                    foreach (var name in employees)
                    {
                        Console.WriteLine(name);
                    }
                }

                else if (option == 3)
                {
                    Console.WriteLine("Goodbye!");
                    return;
                }
            }



        }
    }
}
