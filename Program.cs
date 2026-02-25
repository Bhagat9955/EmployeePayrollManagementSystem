using System;
using MySqlConnector;

class Program
{
    static string connectionString = "Server=localhost;Database=payroll_db;Uid=root;Pwd=BHAGAT;";
    static void Main()
    {
        Console.WriteLine("===== Employee Payroll Management System =====");

        while (true)
        {
            Console.WriteLine("\n1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Update Employee");
            Console.WriteLine("4. Search Employee");
            Console.WriteLine("5. Delete Employee");
            Console.WriteLine("6. Exit");
            Console.Write("Enter Choice: ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ViewEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: SearchEmployee(); break;
                case 5: DeleteEmployee(); break;
                case 6: return;
                default: Console.WriteLine("Invalid Choice"); break;
            }
        }
    }

    static void AddEmployee()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Department: ");
        string dept = Console.ReadLine();

        Console.Write("Basic Salary: ");
        double basic = Convert.ToDouble(Console.ReadLine());

        double hra = basic * 0.20;
        double da = basic * 0.10;
        double deduction = basic * 0.05;
        double net = basic + hra + da - deduction;

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = @"INSERT INTO employees
                            (name, department, basic_salary, hra, da, deductions, net_salary)
                            VALUES (@n,@d,@b,@h,@da,@de,@net)";

            var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@d", dept);
            cmd.Parameters.AddWithValue("@b", basic);
            cmd.Parameters.AddWithValue("@h", hra);
            cmd.Parameters.AddWithValue("@da", da);
            cmd.Parameters.AddWithValue("@de", deduction);
            cmd.Parameters.AddWithValue("@net", net);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Employee Added Successfully!");
        }
    }

    static void ViewEmployees()
    {
        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT * FROM employees";
            var cmd = new MySqlCommand(query, conn);
            var reader = cmd.ExecuteReader();

            Console.WriteLine("\nID | Name | Department | Net Salary");

            while (reader.Read())
            {
                Console.WriteLine($"{reader["id"]} | {reader["name"]} | {reader["department"]} | {reader["net_salary"]}");
            }
        }
    }

    static void UpdateEmployee()
    {
        Console.Write("Enter Employee ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("New Basic Salary: ");
        double basic = Convert.ToDouble(Console.ReadLine());

        double hra = basic * 0.20;
        double da = basic * 0.10;
        double deduction = basic * 0.05;
        double net = basic + hra + da - deduction;

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = @"UPDATE employees 
                             SET basic_salary=@b, hra=@h, da=@da,
                                 deductions=@de, net_salary=@net
                             WHERE id=@id";

            var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@b", basic);
            cmd.Parameters.AddWithValue("@h", hra);
            cmd.Parameters.AddWithValue("@da", da);
            cmd.Parameters.AddWithValue("@de", deduction);
            cmd.Parameters.AddWithValue("@net", net);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Employee Updated Successfully!");
        }
    }

    static void SearchEmployee()
    {
        Console.Write("Enter Name to Search: ");
        string name = Console.ReadLine();

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT * FROM employees WHERE name LIKE @name";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", "%" + name + "%");

            var reader = cmd.ExecuteReader();

            Console.WriteLine("\nID | Name | Department | Net Salary");

            while (reader.Read())
            {
                Console.WriteLine($"{reader["id"]} | {reader["name"]} | {reader["department"]} | {reader["net_salary"]}");
            }
        }
    }

    static void DeleteEmployee()
    {
        Console.Write("Enter Employee ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = "DELETE FROM employees WHERE id=@id";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Employee Deleted Successfully!");
        }
    }
}