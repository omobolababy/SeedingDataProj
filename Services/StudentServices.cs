using SeedingDataProj.Data;
using SeedingDataProj.Model;

namespace SeedingDataProj.Services;

public class StudentServices
{
    public List<Students> Getall()
    {
        return StudentDataStore.StudentsList;
    }

    public void Add(string name, string department, int Score, int age)
    {
        int newId = StudentDataStore.StudentsList.Max(s => s.Id) + 1;

        var student = new Students
        {
            Id = newId,
            Name = name,
            Department = department,
            Age = age,
            score = Score,
        };
        
        StudentDataStore.StudentsList.Add(student);
    }

    public List<Students> GetbyGreaterthan70()
    {
        return StudentDataStore.StudentsList.Where(s => s.score >= 70).OrderBy(s => s.score).ToList();
    }

    public List<Students> GetbyDepartment()
    {
        return StudentDataStore.StudentsList.Where(s => s.Department == "Computer Science").ToList();
    }
    
    public List<Students> GetTop3()
    {
        return StudentDataStore.StudentsList.OrderByDescending(s => s.score).Take(3).ToList();
    }
    
    public List<Students> GetbyBelow50()
    {
        return StudentDataStore.StudentsList.Where(s => s.score <= 50).OrderByDescending(s => s.score).ToList();
    }

    public List<Students> GetbyDepartment2()
    {
        return StudentDataStore.StudentsList.Where(s => s.Department == "Mathematics").ToList();
    }

    public List<object> GroupByDepartmentWithDetails()
    {
        return StudentDataStore.StudentsList.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key, Students = g.Select(s => s.Name) }).Cast<object>().ToList();
    }
    
    public List<object> GetAverageScorePerDepartment()
    {
        return StudentDataStore.StudentsList.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key, AverageScore = g.Average(s => s.score) }).Cast<object>().ToList();
    }
    
    public Students GetTopStudent()
    {
        return StudentDataStore.StudentsList.OrderByDescending(s => s.score).FirstOrDefault();
    }
    
    public List<Students> GetbyAge()
    {
        return StudentDataStore.StudentsList.Where(s => s.Age >= 20 && s.Age <= 23).OrderBy(s => s.Age).ToList();
    }
    
    //Expert
    public List<object> GetDepartmentSummary()
    {
        return StudentDataStore.StudentsList.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key, TotalStudents = g.Count(), AverageScore = g.Average(s => s.score) 
            }
        ).Cast<object>().ToList();
    }
    
    public List<Students> GetAboveAverageAndOlder()
    {
        double overallAverage = StudentDataStore.StudentsList.Average(s => s.score);

        return StudentDataStore.StudentsList.Where(s => s.score > overallAverage && s.Age > 21).ToList();
    }
    
    public List<object> GetStudentGrades()
    {
        return StudentDataStore.StudentsList.Select(s => new
            {
                s.Name,
                Grade = s.score >= 80 ? "A" : s.score >= 60 ? "B" : s.score >= 50 ? "C" : "F"
            })
            .Cast<object>()
            .ToList();
    }
}
