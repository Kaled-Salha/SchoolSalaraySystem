namespace SchoolSalaraySystem
{
    public class Employee
    {
        public string Name { get; set; }
        public string Role { get; set; }
        public int Salary { get; set; }


        public Employee(string name, string role, int salary)
        {
            Name = name;
            Role = role;
            Salary = salary;

        }

    }
}
