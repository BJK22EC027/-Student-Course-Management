
using System;
using System.Collections.Generic;
using System.Linq;

// 1. Create Courses
CourseManager courseManager = new CourseManager();

courseManager.AddCourse(new Course
{
    CourseId = 101,
    CourseName = "C#"
});

courseManager.AddCourse(new Course
{
    CourseId = 102,
    CourseName = "Java"
});

courseManager.AddCourse(new Course
{
    CourseId = 103,
    CourseName = "Python"
});

// 2. Create Student Manager
StudentManager studentManager =
    new StudentManager(courseManager, message =>
        Console.WriteLine("[LOG] " + message));

// 3. Add Students
studentManager.AddStudent(new Student
{
    Id = 1,
    Name = "Vishnu",
    Age = 22,
    CourseId = 101
});

studentManager.AddStudent(new Student
{
    Id = 2,
    Name = "Arun",
    Age = 25,
    CourseId = 102
});

studentManager.AddStudent(new Student
{
    Id = 3,
    Name = "Rahul",
    Age = 19,
    CourseId = 101
});

studentManager.AddStudent(new Student
{
    Id = 4,
    Name = "Anu",
    Age = 28,
    CourseId = 103
});

// 4. List Courses
Console.WriteLine("\n--- COURSE LIST ---");
courseManager.ListCourses();

// 5. List Students
Console.WriteLine("\n--- STUDENT LIST ---");
studentManager.ListStudents();

// 6. Update Student
Console.WriteLine("\n--- UPDATE STUDENT ---");
studentManager.UpdateStudent(2, "Arun Kumar", 26, 102);

// 7. Filter Students Above Age
Console.WriteLine("\n--- STUDENTS ABOVE 21 ---");
List<Student> olderStudents =
    studentManager.GetStudentsAboveAge(21);

studentManager.DisplayStudents(olderStudents);

// 8. Get Students By Course
Console.WriteLine("\n--- STUDENTS IN C# COURSE ---");
List<Student> courseStudents =
    studentManager.GetStudentsByCourse(101);

studentManager.DisplayStudents(courseStudents);

// 9. Delete Student
Console.WriteLine("\n--- DELETE STUDENT ---");
studentManager.DeleteStudent(3);

// 10. Display Final Student List
Console.WriteLine("\n--- FINAL STUDENT LIST ---");
studentManager.ListStudents();


// ---------------- CLASSES ----------------

// Student Class
class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public int CourseId { get; set; }
}

// Course Class
class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = "";
}

// Delegate for Logging
delegate void ActionLogger(string message);


// Course Manager
class CourseManager
{
    private Dictionary<int, Course> courses = new Dictionary<int, Course>();

    public void AddCourse(Course course)
    {
        if (courses.ContainsKey(course.CourseId))
        {
            Console.WriteLine("Course already exists");
            return;
        }

        courses.Add(course.CourseId, course);
        Console.WriteLine("Course added: " + course.CourseName);
    }

    public void ListCourses()
    {
        foreach (Course course in courses.Values)
        {
            Console.WriteLine(
                $"ID: {course.CourseId}, Name: {course.CourseName}");
        }
    }

    public bool CourseExists(int courseId)
    {
        return courses.ContainsKey(courseId);
    }

    public Course GetCourseById(int courseId)
    {
        return courses[courseId];
    }
}


// Student Manager
class StudentManager
{
    private List<Student> students = new List<Student>();

    private CourseManager courseManager;

    private ActionLogger logger;

    public StudentManager(
        CourseManager courseManager,
        ActionLogger logger)
    {
        this.courseManager = courseManager;
        this.logger = logger;
    }

    // Add Student
    public void AddStudent(Student student)
    {
        if (students.Any(s => s.Id == student.Id))
        {
            Console.WriteLine("Student ID already exists");
            return;
        }

        if (!courseManager.CourseExists(student.CourseId))
        {
            Console.WriteLine("Course does not exist");
            return;
        }

        students.Add(student);

        logger("Student added: " + student.Name);
    }

    // List Students
    public void ListStudents()
    {
        foreach (Student student in students)
        {
            Course course =
                courseManager.GetCourseById(student.CourseId);

            Console.WriteLine(
                $"ID: {student.Id}, Name: {student.Name}, " +
                $"Age: {student.Age}, Course: {course.CourseName}");
        }
    }

    // Update Student
    public void UpdateStudent(
        int id,
        string name,
        int age,
        int courseId)
    {
        Student student =
            students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            Console.WriteLine("Student not found");
            return;
        }

        if (!courseManager.CourseExists(courseId))
        {
            Console.WriteLine("Course does not exist");
            return;
        }

        student.Name = name;
        student.Age = age;
        student.CourseId = courseId;

        logger("Student updated: " + student.Name);
    }

    // Delete Student
    public void DeleteStudent(int id)
    {
        Student student =
            students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            Console.WriteLine("Student not found");
            return;
        }

        students.Remove(student);

        logger("Student deleted: " + student.Name);
    }

    // LINQ: Filter Students Above Age
    public List<Student> GetStudentsAboveAge(int age)
    {
        return students
            .Where(s => s.Age > age)
            .ToList();
    }

    // LINQ: Get Students By Course
    public List<Student> GetStudentsByCourse(int courseId)
    {
        return students
            .Where(s => s.CourseId == courseId)
            .ToList();
    }

    // Display Filtered Students
    public void DisplayStudents(List<Student> studentList)
    {
        foreach (Student student in studentList)
        {
            Console.WriteLine(
                $"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}");
        }
    }
}
