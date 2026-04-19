using SeedingDataProj.Model;

namespace SeedingDataProj.Data;

public class StudentDataStore
{
    public static List<Students> StudentsList = new List<Students>()
    {
        new Students { Id = 1, Name = "Lanre", Age= 21, Department = "Physics", score = 89 },
        new Students { Id = 2, Name = "Sarah", Age = 20, Department = "Mathematics", score = 90 },
        new Students { Id = 3, Name = "Rodiah", Age = 25,  Department = "Computer Science", score = 75 },
        new Students { Id = 4, Name = "Maria", Age = 22,  Department = "Biology", score = 54 },
        new Students { Id = 5, Name = "Balikis", Age = 24, Department = "Computer Science", score = 67 },
        new Students { Id = 6, Name = "Bimpe", Age = 29,  Department = "Education", score = 34 },
        new Students { Id = 7, Name = "Abass", Age = 23, Department = "Physics Education", score = 55},
        new Students { Id = 8, Name = "Ryan", Age = 26, Department = "Geophysics", score = 45 },
        new Students { Id = 9, Name = "Jamiu", Age = 24, Department = "Biochemistry", score = 65 },
        new Students { Id = 10, Name = "Abdul Wahab", Age = 23, Department = "Public Admin", score = 70 },
    };
}