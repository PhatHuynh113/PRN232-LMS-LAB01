using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Data;

public static class SeedData
{
    public static void Initialize(Prn232LmsContext context)
    {
        if (context.Students.Any())
            return;

        // =====================================================
        // Semester
        // =====================================================

        var semesters = new List<Semester>();

        for (int i = 1; i <= 5; i++)
        {
            semesters.Add(new Semester
            {
                SemesterName = $"Semester {i}",
                StartDate = new DateTime(2024, i, 1),
                EndDate = new DateTime(2024, i, 28)
            });
        }

        context.Semesters.AddRange(semesters);
        context.SaveChanges();

        // =====================================================
        // Subject
        // =====================================================

        var subjects = new List<Subject>();

        for (int i = 1; i <= 10; i++)
        {
            subjects.Add(new Subject
            {
                SubjectCode = $"SUB{i:000}",
                SubjectName = $"Subject {i}",
                Credit = 3
            });
        }

        context.Subjects.AddRange(subjects);
        context.SaveChanges();

        // =====================================================
        // Course
        // =====================================================

        var courses = new List<Course>();

        for (int i = 1; i <= 20; i++)
        {
            courses.Add(new Course
            {
                CourseName = $"Course {i}",
                SemesterId = ((i - 1) % 5) + 1,
                SubjectId = ((i - 1) % 10) + 1
            });
        }

        context.Courses.AddRange(courses);
        context.SaveChanges();

        // =====================================================
        // Student
        // =====================================================

        var students = new List<Student>();

        for (int i = 1; i <= 50; i++)
        {
            students.Add(new Student
            {
                FullName = $"Student {i}",
                Email = $"student{i}@gmail.com",
                DateOfBirth = new DateTime(2003, 1, 1).AddDays(i)
            });
        }

        context.Students.AddRange(students);
        context.SaveChanges();

        // =====================================================
        // Enrollment
        // =====================================================

        var enrollments = new List<Enrollment>();

        int enrollmentCount = 1;

        for (int studentId = 1; studentId <= 50; studentId++)
        {
            for (int courseId = 1; courseId <= 10; courseId++)
            {
                enrollments.Add(new Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    EnrollDate = DateTime.Now.AddDays(-enrollmentCount),
                    Status = (enrollmentCount % 4) switch
                    {
                        0 => "Completed",
                        1 => "Active",
                        2 => "Dropped",
                        _ => "Waiting"
                    }
                });

                enrollmentCount++;

                if (enrollmentCount > 500)
                    break;
            }

            if (enrollmentCount > 500)
                break;
        }

        context.Enrollments.AddRange(enrollments);

        context.SaveChanges();
    }
}