using System;
using MySql.Data.MySqlClient;

class Program
{
    static string connectionString = "server=localhost;database=payroll_db;user=root;password=BHAGAT;";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n==== Employee Payroll System ====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Delete Employee");
            Console.WriteLine("4. Exit");
            Console.Write("Enter Choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ViewEmployees(); break;
                case 3: DeleteEmployee(); break;
                case 4: return;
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

        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO employees(name,department,basic_salary,hra,da,deductions,net_salary) VALUES(@n,@d,@b,@h,@da,@de,@net)";
            MySqlCommand cmd = new MySqlCommand(query, conn);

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
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT * FROM employees";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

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

        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "DELETE FROM employees WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            Console.WriteLine("Employee Deleted Successfully!");
        }
    }
}