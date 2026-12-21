using LmsLinq.Data;
using LmsLinq.Models;

var db = LmsDb.CreateSeeded(seed: 42);

// Q01
var today = new DateTime(2026, 3, 15);

var inactiveStudentsMethod = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025)
    .Where(student => student.User.LastLoginAtUtc == null ||
                      student.User.LastLoginAtUtc <= today.AddDays(-30))
    .OrderBy(student => student.User.LastLoginAtUtc ?? DateTime.MinValue)
    .Select(student => new
    {
        student.StudentNumber,
        Name = student.User.FirstName + " " + student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc
    });

Console.WriteLine("\n========== Q01 Method Syntax ==========");
foreach (var student in inactiveStudentsMethod)
{
    Console.WriteLine($"{student.StudentNumber} {student.Name} last login: {(student.LastLogin == null ? "never" : student.LastLogin.Value.ToString("yyyy-MM-dd"))}");
}

var inactiveStudentsQuery =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025
    where student.User.LastLoginAtUtc == null ||
          student.User.LastLoginAtUtc <= today.AddDays(-30)
    orderby student.User.LastLoginAtUtc ?? DateTime.MinValue
    select new
    {
        student.StudentNumber,
        Name = student.User.FirstName + " " + student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc
    };

Console.WriteLine("\n========== Q01 Query Syntax ==========");
foreach (var student in inactiveStudentsQuery)
{
    Console.WriteLine($"{student.StudentNumber} {student.Name} last login: {(student.LastLogin == null ? "never" : student.LastLogin.Value.ToString("yyyy-MM-dd"))}");
}

// Q02 - Lesson plan of the first module of CS101
var cs101 = db.CourseList.First(course => course.Code == "CS101");
var firstModule = cs101.Modules.OrderBy(module => module.SortOrder).First();

var cs101LessonsMethod = firstModule.Lessons
    .OrderBy(lesson => lesson.SortOrder)
    .Select(lesson => new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0
    });

Console.WriteLine("\n========== Q02 Method Syntax ==========");
var lessonNumber = 1;
foreach (var lesson in cs101LessonsMethod)
{
    Console.WriteLine($"{lessonNumber}. {lesson.Title} ({lesson.Minutes} min)");
    lessonNumber++;
}
Console.WriteLine($"Total time: {firstModule.Lessons.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

var cs101LessonsQuery =
    from course in db.CourseList
    from module in course.Modules
    from lesson in module.Lessons
    where course.Code == "CS101" && module.SortOrder == 1
    orderby lesson.SortOrder
    select new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0
    };

Console.WriteLine("\n========== Q02 Query Syntax ==========");
lessonNumber = 1;
foreach (var lesson in cs101LessonsQuery)
{
    Console.WriteLine($"{lessonNumber}. {lesson.Title} ({lesson.Minutes} min)");
    lessonNumber++;
}
Console.WriteLine($"Total time: {cs101LessonsQuery.Sum(lesson => lesson.Minutes)} min");

// Q03 
var emptySections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section => !section.Enrollments.Any())
    .OrderBy(section => section.SectionCode);

Console.WriteLine("\n========== Q03 ==========");
foreach (var section in emptySections)
{
    Console.WriteLine($"{section.SectionCode} {section.Course.Title} (capacity {section.Capacity})");
}

// Q04
var seniorInstructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5);

Console.WriteLine("\n========== Q04 ==========");
foreach (var instructor in seniorInstructors)
{
    Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd} {instructor.User.FirstName} {instructor.User.LastName}, {instructor.AcademicTitle}");
}

// Q05 
var selectedStudent = db.StudentList.First(student => student.StudentNumber == "S202500108");
var studentWeek = selectedStudent.Enrollments
    .Where(enrollment => enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots.Select(slot => new
    {
        Slot = slot,
        CourseCode = enrollment.Section.Course.Code,
        CourseTitle = enrollment.Section.Course.Title,
        Room = enrollment.Section.Location
    }))
    .OrderBy(item => item.Slot.DayCode == 'S' ? 0 :
                     item.Slot.DayCode == 'M' ? 1 :
                     item.Slot.DayCode == 'T' ? 2 :
                     item.Slot.DayCode == 'W' ? 3 :
                     item.Slot.DayCode == 'R' ? 4 : 5)
    .ThenBy(item => item.Slot.StartTime);

Console.WriteLine("\n========== Q05 ==========");
foreach (var classItem in studentWeek)
{
    Console.WriteLine($"{classItem.Slot.DayCode} {classItem.Slot.StartTime:HH:mm}-{classItem.Slot.EndTime:HH:mm} {classItem.CourseCode} {classItem.CourseTitle} @ {classItem.Room}");
}

// Q06 - Instructor sections with capacity, fill percentage and waitlist
var selectedInstructor = db.InstructorList.First(instructor => instructor.EmployeeNumber == "EMP-2015-1000");
var instructorSections = selectedInstructor.SectionAssignments
    .Where(assignment => assignment.Section.Term.TermCode == "2026-SPRING")
    .Select(assignment => new
    {
        Section = assignment.Section,
        Enrolled = assignment.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1),
        Waitlist = assignment.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4)
    })
    .OrderByDescending(item => (double)item.Enrolled / item.Section.Capacity);

Console.WriteLine("\n========== Q06 ==========");
foreach (var item in instructorSections)
{
    var fillPercent = (int)Math.Round((double)item.Enrolled / item.Section.Capacity * 100);
    Console.WriteLine($"{item.Section.SectionCode} {item.Enrolled}/{item.Section.Capacity} ({fillPercent}%) waitlist {item.Waitlist}");
}

// Q07 - Total collected and largest payment for every payment method
var paymentSummary = db.PaymentMethodList
    .Select(method => new
    {
        Method = method,
        Payments = method.Payments.Where(payment => payment.Status == 2).ToList()
    })
    .Select(item => new
    {
        item.Method.Name,
        Total = item.Payments.Sum(payment => payment.Amount),
        Largest = item.Payments.Select(payment => payment.Amount).DefaultIfEmpty(0m).Max()
    })
    .OrderByDescending(item => item.Total);

Console.WriteLine("\n========== Q07 ==========");
foreach (var item in paymentSummary)
{
    Console.WriteLine($"{item.Name} {item.Total:N0} EGP largest {item.Largest:N0}");
}

// Q08 - Instructors with no section this term
var freeInstructors = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments.Any(assignment => assignment.Section.Term.TermCode == "2026-SPRING"));

Console.WriteLine("\n========== Q08 ==========");
foreach (var instructor in freeInstructors)
{
    Console.WriteLine($"{instructor.Department.Code} {instructor.User.FirstName} {instructor.User.LastName} ({instructor.AcademicTitle})");
}

// Q09 - Search courses containing "data"
var searchText = "data";
var matchingCourses = db.CourseList
    .Where(course => course.Code.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                     course.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase));
var matchingPrograms = db.ProgramList
    .Where(program => program.Code.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                      program.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
var matchingDepartments = db.DepartmentList
    .Where(department => department.Code.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                         department.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
var globalResults = matchingCourses.Select(course => $"Course: {course.Code} {course.Title}")
    .Concat(matchingPrograms.Select(program => $"Program: {program.Code} {program.Name}"))
    .Concat(matchingDepartments.Select(department => $"Department: {department.Code} {department.Name}"))
    .ToList();

Console.WriteLine("\n========== Q09 ==========");
Console.WriteLine($"{globalResults.Count} results; Courses tab:");
foreach (var course in matchingCourses.OrderBy(course => course.Code))
{
    Console.WriteLine($"{course.Code} {course.Title}");
}

// Q10 - Next student to promote from waitlist when a section has free seats
var sectionsToPromote = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) < section.Capacity)
    .Where(section => section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4))
    .Select(section => new
    {
        Section = section,
        NextStudent = section.Enrollments
            .Where(enrollment => enrollment.EnrollmentStatusId == 4)
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .FirstOrDefault()
    })
    .Where(item => item.NextStudent != null)
    .OrderBy(item => item.Section.SectionCode);

Console.WriteLine("\n========== Q10 ==========");
foreach (var item in sectionsToPromote)
{
    Console.WriteLine($"{item.Section.SectionCode}: promote {item.NextStudent!.Student.StudentNumber} (waitlist #{item.NextStudent.WaitlistPosition})");
}

// Q11 
var rosterSection = db.SectionList.First(section => section.SectionCode == "CS101-T6-S1");
var rosterPage = rosterSection.Enrollments
    .Where(enrollment => enrollment.EnrollmentStatusId == 1)
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10)
    .Take(10);

Console.WriteLine("\n========== Q11 ==========");
Console.WriteLine(string.Join(" | ", rosterPage.Select(enrollment =>
    $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}")));

// Q12 
var selectedInvoice = db.InvoiceList.First(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

Console.WriteLine("\n========== Q12 ==========");
foreach (var item in selectedInvoice.Items)
{
    Console.WriteLine($"{item.Description} {item.LineAmount ?? item.Quantity * item.UnitPrice}");
}
Console.WriteLine($"Total {selectedInvoice.TotalAmount} Paid {selectedInvoice.PaidAmount} Remaining {selectedInvoice.TotalAmount - selectedInvoice.PaidAmount}");

// Q13 
var unpaidStudentEmails = db.InvoiceList
    .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
    .Select(invoice => invoice.Student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .ToList();

Console.WriteLine("\n========== Q13 ==========");
for (var batchStart = 0; batchStart < unpaidStudentEmails.Count; batchStart += 100)
{
    var currentBatch = unpaidStudentEmails.Skip(batchStart).Take(100).ToList();
    Console.WriteLine($"batch of {currentBatch.Count}: {currentBatch.First()} .. {currentBatch.Last()}");
}

// Q14 
var advisee = db.StudentList.First(student => student.StudentNumber == "S202400059");
var activeMembership = advisee.Memberships.FirstOrDefault(membership => membership.IsActive) ?? advisee.Memberships.First();
var programCourses = activeMembership.Program.ProgramCourses.Select(programCourse => programCourse.Course);
var passedProgramCourses = programCourses
    .Where(course => advisee.Enrollments.Any(enrollment =>
        enrollment.Section.CourseId == course.Id &&
        enrollment.FinalScore.HasValue &&
        enrollment.FinalScore.Value >= course.PassingScore))
    .ToList();
var nextCourses = programCourses
    .Where(course => !advisee.Enrollments.Any(enrollment =>
        enrollment.Section.CourseId == course.Id &&
        enrollment.FinalScore.HasValue &&
        enrollment.FinalScore.Value >= course.PassingScore))
    .Where(course => course.Prerequisites.All(prerequisite => advisee.Enrollments.Any(enrollment =>
        enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId &&
        enrollment.FinalScore.HasValue &&
        enrollment.FinalScore.Value >= prerequisite.MinimumGradePercent)))
    .OrderBy(course => course.Code);

Console.WriteLine("\n========== Q14 ==========");
Console.WriteLine($"{activeMembership.Program.Code}, passed {passedProgramCourses.Count} courses");
Console.WriteLine(string.Join(", ", nextCourses.Select(course => course.Code)));

// Q15 
var probationEnrollments = db.StudentList
    .Where(student => student.CurrentGpa.HasValue && student.CurrentGpa.Value < 2.0m)
    .SelectMany(student => student.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatusId == 1 &&
                             enrollment.Section.Term.TermCode == "2026-SPRING" &&
                             enrollment.AttendanceRecords.Any(record => !record.AttendanceStatus.CountsAsPresent))
        .Select(enrollment => new
        {
            Student = student,
            Course = enrollment.Section.Course
        }))
    .OrderBy(item => item.Student.CurrentGpa)
    .ThenBy(item => item.Student.StudentNumber)
    .ThenBy(item => item.Course.Code);

Console.WriteLine("\n========== Q15 ==========");
foreach (var item in probationEnrollments)
{
    Console.WriteLine($"{item.Student.StudentNumber} {item.Student.CurrentGpa:F2} {item.Course.Code}");
}

// Q16 
var perfectAttendance = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING")
    .Where(enrollment => enrollment.Section.AttendanceSessions.Count > 0)
    .Where(enrollment => enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count)
    .Where(enrollment => enrollment.AttendanceRecords.All(record =>
        record.AttendanceStatus.CountsAsPresent && record.MinutesLate == 0));

Console.WriteLine("\n========== Q16 ==========");
foreach (var enrollment in perfectAttendance)
{
    Console.WriteLine($"{enrollment.Student.StudentNumber} {enrollment.Section.Course.Code} ({enrollment.Section.AttendanceSessions.Count} sessions)");
}

// Q17 
var atRiskStudents = db.StudentList
    .Where(student => student.CurrentGpa.HasValue && student.CurrentGpa.Value < 2.0m)
    .Where(student => student.Enrollments.Any(enrollment =>
        enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == "2026-SPRING"))
    .Select(student => new
    {
        Student = student,
        Debt = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(item => item.Debt > 0)
    .OrderBy(item => item.Student.CurrentGpa)
    .ThenByDescending(item => item.Debt);

Console.WriteLine("\n========== Q17 ==========");
foreach (var item in atRiskStudents)
{
    Console.WriteLine($"{item.Student.StudentNumber} GPA {item.Student.CurrentGpa:F2} owes {item.Debt}");
}

// Q18 
var hardestCourses = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" && enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => enrollment.Section.Course)
    .Select(courseEnrollments => new
    {
        Course = courseEnrollments.Key,
        Average = courseEnrollments.Average(enrollment => enrollment.FinalScore!.Value),
        Minimum = courseEnrollments.Min(enrollment => enrollment.FinalScore!.Value),
        Maximum = courseEnrollments.Max(enrollment => enrollment.FinalScore!.Value)
    })
    .OrderBy(item => item.Average)
    .Take(5);

Console.WriteLine("\n========== Q18 ==========");
foreach (var item in hardestCourses)
{
    Console.WriteLine($"{item.Course.Code} avg {item.Average:F2} min {item.Minimum:F2} max {item.Maximum:F2}");
}

// Q19 
var transcriptStudent = db.StudentList.First(student => student.StudentNumber == "S202300178");
var transcript = transcriptStudent.Enrollments
    .Where(enrollment => enrollment.FinalGrade != null)
    .OrderBy(enrollment => enrollment.Section.Term.TermCode)
    .ThenBy(enrollment => enrollment.Section.Course.Code);

Console.WriteLine("\n========== Q19 ==========");
foreach (var enrollment in transcript)
{
    var creditsEarned = enrollment.FinalScore.HasValue &&
                        enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore
        ? enrollment.Section.Course.CreditHours
        : 0;
    Console.WriteLine($"{enrollment.Section.Term.TermCode} {enrollment.Section.Course.Code} {enrollment.FinalGrade} {creditsEarned}h");
}
var lastTermStudied = transcriptStudent.Enrollments
    .Where(enrollment => enrollment.FinalGrade != null)
    .Select(enrollment => enrollment.Section.Term.TermCode)
    .OrderByDescending(termCode => termCode)
    .FirstOrDefault();
Console.WriteLine($"Last term studied: {lastTermStudied ?? "None"}");

// Q20 
var coursesNeedingSections = db.CourseList
    .Where(course => course.Sections.Any(section => section.Term.TermCode == "2026-SPRING"))
    .Where(course => course.Sections
        .Where(section => section.Term.TermCode == "2026-SPRING")
        .All(section => section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) >= Math.Ceiling(section.Capacity * 0.8)))
    .Where(course => course.Sections
        .Where(section => section.Term.TermCode == "2026-SPRING")
        .Any(section => section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)))
    .Select(course => new
    {
        course.Code,
        SectionCount = course.Sections.Count(section => section.Term.TermCode == "2026-SPRING")
    })
    .OrderBy(item => item.Code);

Console.WriteLine("\n========== Q20 ==========");
foreach (var course in coursesNeedingSections)
{
    Console.WriteLine($"{course.Code}: {course.SectionCount} sections");
}

Console.ReadKey();