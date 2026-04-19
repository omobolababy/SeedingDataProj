using SeedingDataProj.Services;

namespace SeedingDataProj.DisplayHandler;

public class StudentDisplay
{
    static StudentServices _studentService = new StudentServices();

    public static void Display()
    {
        while (true)
        {
            Console.WriteLine("\n==== STUDENT MENU ====");
            Console.WriteLine("1. View All Students");
            Console.WriteLine("2. Add Student");
            Console.WriteLine("3. View Top 3 Students");
            Console.WriteLine("4. View Students > 70");
            Console.WriteLine("5. View Computer Science Students");
            Console.WriteLine("6. Count Mathematics Students");
            Console.WriteLine("7. Group By Department");
            Console.WriteLine("8. Average Score Per Department");
            Console.WriteLine("9. Top Student");
            Console.WriteLine("10. Age 20 - 23");
            Console.WriteLine("11. Department Summary");
            Console.WriteLine("12. Above Average & Age > 21");
            Console.WriteLine("13. Student Grades");
            Console.WriteLine("14. Students Below 50");
            Console.WriteLine("15. Exit");

            Console.Write("Select option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAll();
                    break;
                case "2":
                    AddStudent();
                    break;
                case "3":
                    ViewTop3();
                    break;
                case "4":
                    ViewAbove70();
                    break;
                case "5":
                    ViewComputerScience();
                    break;
                case "6":
                    ViewMathematics();
                    break;
                case "7":
                    GroupByDepartment();
                    break;
                case "8":
                    AveragePerDepartment();
                    break;
                case "9":
                    TopStudent();
                    break;
                case "10":
                    AgeRange();
                    break;
                case "11":
                    DepartmentSummary();
                    break;
                case "12":
                    AboveAverage();
                    break;
                case "13":
                    Grades();
                    break;
                case "14":
                    ViewBelow50();
                    break;
                case "15":
                    return;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }
    
    
    //  1. View All
private static void ViewAll()
{
    var students = _studentService.Getall();

    Console.WriteLine("\n---- Students ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Id} - {student.Name} - {student.Department} - {student.Age} - {student.score}");
    }
}

// Add Students
private static void AddStudent()
{
    Console.Write("Enter name: ");
    var name = Console.ReadLine();

    Console.Write("Enter department: ");
    var dept = Console.ReadLine();

    Console.Write("Enter score: ");
    var score = int.Parse(Console.ReadLine());

    Console.Write("Enter age: ");
    var age = int.Parse(Console.ReadLine());

    _studentService.Add(name, dept, score, age);

    Console.WriteLine("Student added successfully!");
}

//  3. Top 3
private static void ViewTop3()
{
    var students = _studentService.GetTop3();

    Console.WriteLine("\n---- Top 3 Students ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Name} - {student.score}");
    }
}

//  4. > 70
private static void ViewAbove70()
{
    var students = _studentService.GetbyGreaterthan70();

    Console.WriteLine("\n---- Students Above 70 ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Name} - {student.score}");
    }
}

//  5. Computer Science
private static void ViewComputerScience()
{
    var students = _studentService.GetbyDepartment();

    Console.WriteLine("\n---- Computer Science ----");

    foreach (var student in students)
    {
        Console.WriteLine(student.Name);
    }
}

//  6. Mathematics
private static void ViewMathematics()
{
    var students = _studentService.GetbyDepartment2();

    Console.WriteLine("\n---- Mathematics ----");
    Console.WriteLine($"Number of students: {students.Count}");

    foreach (var student in students)
    {
        Console.WriteLine(student.Name);
    }
}

//  7. Group By Department
private static void GroupByDepartment()
{
    var groups = _studentService.GroupByDepartmentWithDetails();

    Console.WriteLine("\n---- Grouped By Department ----");

    foreach (var group in groups)
    {
        Console.WriteLine(group);
    }
}

//  8. Average Per Department
private static void AveragePerDepartment()
{
    var avg = _studentService.GetAverageScorePerDepartment();

    Console.WriteLine("\n---- Average Score Per Department ----");

    foreach (var item in avg)
    {
        Console.WriteLine(item);
    }
}

// Top Student
    private static void TopStudent()
    {
        var student = _studentService.GetTopStudent();

        Console.WriteLine("\n---- Top Student ----");

        Console.WriteLine($"{student.Name} - {student.score}");
    }

//  10. Age Range
private static void AgeRange()
{
    var students = _studentService.GetbyAge();

    Console.WriteLine("\n---- Age 20 - 23 ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Name} - {student.Age}");
    }
}

//  Department Summary
    private static void DepartmentSummary()
    {
        var data = _studentService.GetDepartmentSummary();

        Console.WriteLine("\n---- Department Summary ----");

        foreach (var item in data)
        {
            Console.WriteLine(item);
        }
    }

//  12. Above Average & Age > 21
private static void AboveAverage()
{
    var students = _studentService.GetAboveAverageAndOlder();

    Console.WriteLine("\n---- Above Average & Age > 21 ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Name} - {student.score}");
    }
}

//  13. Student Grades
private static void Grades()
{
    var grades = _studentService.GetStudentGrades();

    Console.WriteLine("\n---- Student Grades ----");

    foreach (var grade in grades)
    {
        Console.WriteLine(grade);
    }
}

private static void ViewBelow50()
{
    var students = _studentService.GetbyBelow50();

    Console.WriteLine("\n---- Students Below 50 ----");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.Name} - {student.score}");
    }
}
}