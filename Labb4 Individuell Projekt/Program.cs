using Labb4_Individuell_Projekt.Data;
using Labb4_Individuell_Projekt.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Labb4_Individuell_Projekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            string? errorMessage = null;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("|==== Meny ====|");
                Console.WriteLine("1. Visa alla elever");
                Console.WriteLine("2. Visa elever i en klass");
                Console.WriteLine("3. Lägg till ny elev");
                Console.WriteLine("4. Visa personal");
                Console.WriteLine("5. Lägg till ny personal");
                Console.WriteLine("6. Visa aktiva kurser");
                Console.WriteLine("7. Visa antal lärare per avdelning");
                Console.WriteLine("8. Sätt betyg");
                Console.WriteLine("9. Visa studentinformation");
                Console.WriteLine("0. Avsluta Program");

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }
                string? userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        ShowAllStudents();
                        break;
                    case "2":
                        ShowClassRoster();
                        break;
                    case "3":
                        AddStudent();
                        break;
                    case "4":
                        ShowStaff();
                        break;
                    case "5":
                        AddStaff();
                        break;
                    case "6":
                        ShowActiveCourses();
                        break;
                    case "7":
                        ShowTeachersPerDepartment();
                        break;
                    case "8":
                        SetGrade();
                        break;
                    case "9":
                        ShowStudentInformation();
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        errorMessage = "Fel input. Skriv ett tal mellan 0-9"; 
                        break;
                }
            }
        }

        // 1. Show all students
        static void ShowAllStudents()
        {
            using var context = new SchoolDbContext();
            bool validInput = false;
            string? errorMessage = null;
            var nameSorting = "FirstName";
            var sortChoice = "ASC";

            // Choosing First or Last Name sorting

            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vad vill du sortera efter?");
                Console.WriteLine("1. Förnamn");
                Console.WriteLine("2. Efternamn");

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                string? userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        nameSorting = "FirstName";
                        validInput = true;
                        break;
                    case "2":
                        nameSorting = "LastName";
                        validInput = true;
                        break;
                    default:
                        errorMessage = "Fel input. Skriv 1 eller 2";
                        break;
                }

            }

            // Choosing ASC Or DESC sorting
            validInput = false;
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Hur ska data sorteras?");
                Console.WriteLine("1. Från A-Ö");
                Console.WriteLine("2. Från Ö-A");

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                string? userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        sortChoice = "ASC";
                        validInput = true;
                        break;
                    case "2":
                        sortChoice = "DESC";
                        validInput = true;
                        break;
                    default:
                        errorMessage = "Fel input. Skriv 1 eller 2";
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("Hämtar data...");
            var query = context.Students.AsQueryable();

            // If user selected FirstName
            if (nameSorting == "FirstName")
            {
                if (sortChoice == "ASC")
                {
                    query = query.OrderBy(student => student.FirstName);
                }

                else
                {
                    query = query.OrderByDescending(student => student.FirstName);
                }
            }

            // If user selected LastName
            else
            {
                if (sortChoice == "ASC")
                {
                    query = query.OrderBy(student => student.LastName);
                }

                else
                {
                    query = query.OrderByDescending(student => student.LastName);
                }
            }

            Console.Clear();
            Console.WriteLine("|==== Alla Elever ====|");

            var studentList = query.ToList();

            foreach (var student in studentList)
            {
                Console.WriteLine($"{student.Id}. {student.FirstName} {student.LastName}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();

        }

        // 2. Show students in a class
        static void ShowClassRoster()
        {
            using var context = new SchoolDbContext();
            var query = context.Classes.AsQueryable();
            var classList = query.ToList();
            var selectedClassId = 0;
            bool validInput = false;
            string? errorMessage = null;

            // Choosing class
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vilken klass vill du se?");

                foreach (var schoolClass in classList)
                {
                    Console.WriteLine($"{schoolClass.Id}. {schoolClass.Name}");
                }

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                int userInput = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

                if (classList.Any(schoolClass => schoolClass.Id == userInput))
                {
                    selectedClassId = userInput;
                    validInput = true;
                }
                else
                {
                    errorMessage = "Fel input. Skriv ett giltigt klassnummer.";
                }

            }
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            var selectedClass = classList.FirstOrDefault(schoolClass => schoolClass.Id == selectedClassId);
            var studentList = context.Students.Where(student => student.ClassId == selectedClassId).ToList();

            Console.Clear();
            Console.WriteLine($"|==== Elever i {selectedClass?.Name} ====|");

            foreach (var student in studentList)
            {
                Console.WriteLine($"{student.Id}. {student.FirstName} {student.LastName}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        // 3. Add new student
        static void AddStudent()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();
            var classList = context.Classes.ToList();
            string? firstName = "";
            string? lastName = "";
            string? socialSecurityNumber = "";

            Console.Clear();

            while (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 50)
            {
                Console.Clear();
                Console.WriteLine("|==== Lägg till ny elev ====|");
               
                Console.WriteLine("\nSkriv förnamn\n(max 50 tecken)");
                firstName = Console.ReadLine() ?? "";
            }

            while (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 50)
            {
                Console.Clear();
                Console.WriteLine("Skriv efternamn\n(max 50 tecken)");
                lastName = Console.ReadLine() ?? "";
            }

            while (socialSecurityNumber.Length != 13)
            {
                Console.Clear();
                Console.WriteLine("Skriv personnummer\nÅÅÅÅMMDD-XXXX");
                socialSecurityNumber = Console.ReadLine() ?? "";
            }
            Console.Clear();
            // Choosing class

            List<string> classOptions = new List<string>();
            List<int> classIds = new List<int>();

            foreach (var schoolClass in classList)
            {
                classOptions.Add(schoolClass.Name);
                classIds.Add( schoolClass.Id );
            }

            int selectedClassId = ChooseId("Vilken klass ska eleven gå i?", classOptions, classIds);

            try
            {
                Student newStudent = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    SocialSecurityNumber = socialSecurityNumber,
                    ClassId = selectedClassId
                };

                context.Students.Add(newStudent);
                context.SaveChanges();

                Console.Clear();
                Console.WriteLine($"Eleven {firstName} {lastName} har lagts till!");
            }

            catch (Exception exception)
            {
                Console.Clear();
                ErrorMessage($"Eleven kunde inte sparas: {exception.Message}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        // 4. Show staff
        static void ShowStaff()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();
            bool validInput = false;
            string? errorMessage = null;
            var staffChoice = "All";
            int selectedRoleId = 0;
            var staffRoleList = context.StaffRoles.ToList();

            // Choosing all staff or one category
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vilken personal vill du se?");
                Console.WriteLine("1. All personal");
                Console.WriteLine("2. Välj en kategori");

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                string? userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        staffChoice = "All";
                        validInput = true;
                        break;
                    case "2":
                        staffChoice = "Category";
                        validInput = true;
                        break;
                    default:
                        errorMessage = "Fel input. Skriv 1 eller 2";
                        break;
                }
            }

            // Choosing category
            if (staffChoice == "Category")
            {
                validInput = false;
                while (!validInput)
                {
                    Console.Clear();
                    Console.WriteLine("Vilken kategori vill du se?");

                    // Printing a list of available roles
                    foreach (var staffRole in staffRoleList)
                    {
                        Console.WriteLine($"{staffRole.Id}. {staffRole.Name}");
                    }

                    if (errorMessage != null)
                    {
                        ErrorMessage(errorMessage);
                        errorMessage = null;
                    }

                    int userInput = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

                    if (staffRoleList.Any(staffRole => staffRole.Id == userInput))
                    {
                        selectedRoleId = userInput;
                        validInput = true;
                    }
                    else
                    {
                        errorMessage = "Fel input. Skriv ett giltigt nummer.";
                    }
                }
            }

            Console.Clear();
            Console.WriteLine("Hämtar data...");

            List<Staff> staffList;

            if (staffChoice == "Category")
            {
                staffList = context.Staff.Include(staff => staff.StaffRole).Where(staff => staff.StaffRoleId == selectedRoleId).ToList();
            }
            else
            {
                staffList = context.Staff.Include(staff => staff.StaffRole).ToList();
            }

            Console.Clear();
            Console.WriteLine("|==== Personal ====|");

            foreach (var staff in staffList)
            {
                Console.WriteLine($"{staff.Id}. {staff.FirstName} {staff.LastName} | {staff.StaffRole.Name}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        // 5. Add new staff
        static void AddStaff()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();
            var departmentList = context.Departments.ToList();
            var staffRoleList = context.StaffRoles.ToList();
            decimal salary = 0;
            string? errorMessage = null;
            string? firstName = "";
            string? lastName = "";
            string? socialSecurityNumber = "";
            DateTime dateOfEmployment = DateTime.MinValue;

            while (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 50)
            {
                Console.Clear();
                Console.WriteLine("|==== Lägg till ny personal ====|");
                Console.WriteLine("\nSkriv förnamn\n(max 50 tecken)");
                firstName = Console.ReadLine() ?? "";
            }

            while (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 50)
            {
                Console.Clear();
                Console.WriteLine("Skriv efternamn\n(max 50 tecken)");
                lastName = Console.ReadLine() ?? "";
            }

            while (socialSecurityNumber.Length != 13)
            {
                Console.Clear();
                Console.WriteLine("Skriv personnummer\nÅÅÅÅMMDD-XXXX");
                socialSecurityNumber = Console.ReadLine() ?? "";
            }

            while (dateOfEmployment == DateTime.MinValue)
            {
                Console.Clear();
                Console.WriteLine("Skriv in startdatum\nÅÅÅÅ-MM-DD");

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                dateOfEmployment = DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result) ? result : DateTime.MinValue;

                if (dateOfEmployment == DateTime.MinValue)
                {
                    errorMessage = "Fel input. Skriv ett giltigt datum.";
                }
            }

            // Choosing department
            List<string> departmentOptions = new List<string>();
            List<int> departmentIds = new List<int>();

            foreach (var department in departmentList) 
            {
                departmentOptions.Add(department.Name);
                departmentIds.Add(department.Id);
            }

            int selectedDepartmentId = ChooseId("Vilken avdelning ska den anställda jobba i?", departmentOptions, departmentIds);

            // Choosing role
            List<string> roleOptions = new List<string>();
            List<int> roleIds = new List<int>();

            foreach (var role in staffRoleList)
            {
                roleOptions.Add(role.Name);
                roleIds.Add(role.Id);
            }

            int selectedRoleId = ChooseId("Vilken roll ska den anställda ha?", roleOptions, roleIds);

            // Choosing salary
            bool validSalary = false;
            while (!validSalary)
            {
                Console.Clear();
                Console.WriteLine("Vad blir deras lön?");

                
                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                decimal userInput = decimal.TryParse(Console.ReadLine(), out decimal result) ? result : 0;

                if (userInput > 0 && userInput < 100000000)
                {
                    salary = userInput;
                    validSalary = true;
                }
                else
                {
                    errorMessage = "Fel input. Skriv ett giltigt tal.";
                }
            }
            try
            {
                Staff newStaff = new Staff
                {
                    FirstName = firstName,
                    LastName = lastName,
                    SocialSecurityNumber = socialSecurityNumber,
                    DateOfEmployment = DateOnly.FromDateTime(dateOfEmployment),
                    DepartmentId = selectedDepartmentId,
                    StaffRoleId = selectedRoleId,
                    Salary = salary
                };

                context.Staff.Add(newStaff);
                context.SaveChanges();

                Console.Clear();
                Console.WriteLine($"{firstName} {lastName} har lagts till i personalen");
            }

            catch(Exception exception) 
            {
                Console.Clear();
                ErrorMessage($"Personal kunde inte sparas: {exception.Message}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }


        // 6. Show active courses
        static void ShowActiveCourses()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();

            var courseList = context.Courses.Where(courses => courses.IsActive).ToList();

            Console.Clear();
            Console.WriteLine("|==== Aktiva kurser ====|");

            foreach (var course in courseList)
            {
                Console.WriteLine($"{course.Id}. {course.Name}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }


        // 7. Show number of teachers per department
        static void ShowTeachersPerDepartment()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();

            var departmentList = context.Departments.ToList();

            var teacherList = context.Staff.Where(staff => staff.StaffRole.Name == "Lärare").ToList();

            Console.Clear();
            Console.WriteLine("|==== Lärare per avdelning ====|");

            foreach (var department in departmentList)
            {
                Console.WriteLine($"|=={department.Name}==|");
                int teacherCount = teacherList.Count(staff => staff.DepartmentId == department.Id);

                if (teacherCount > 0)
                {
                    Console.WriteLine($"Antal lärare: {teacherCount}\n");
                }
                else
                {
                    Console.WriteLine("Inga lärare\n");
                }
              
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        // 8. Set grade
        static void SetGrade()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();

            // Choosing class
            var classList = context.Classes.ToList();
            List<string> classOptions = new List<string>();
            List<int> classIds = new List<int>();

            foreach (var schoolclass in classList) 
            {
                classOptions.Add(schoolclass.Name);
                classIds.Add(schoolclass.Id);
            }

            int selectedClassId = ChooseId("Vilken klass ska du sätta betyg i?", classOptions, classIds);

            // Choosing student
            var studentList = context.Students.Where(student => student.Class.Id == selectedClassId).ToList();
            List<string> studentOptions = new List<string>();
            List<int> studentIds = new List<int>();

            foreach (var student in studentList)
            {
                studentOptions.Add($"{student.FirstName} {student.LastName}");
                studentIds.Add(student.Id);
            }

            int selectedStudentId = ChooseId("Vilken elev ska du sätta betyg på?", studentOptions, studentIds);

            // Choosing course
            var studentCourseList = context.Enrollments.Include(student => student.Course)
                .Where(enrollment => enrollment.StudentId == selectedStudentId)
                .ToList();

            if (studentCourseList.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("Eleven är inte inskriven i någon kurs\n");
                Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
                Console.ReadKey();
                return;
            }

            List<string> courseOptions = new List<string>();
            List<int> enrollmentIds = new List<int>();

            foreach (var course in studentCourseList)
            {
                courseOptions.Add(course.Course.Name);
                enrollmentIds.Add(course.Id);
            }

            int selectedCourse = ChooseId("Vilken kurs ska du sätta betyg i?", courseOptions, enrollmentIds);

            // Choosing teacher
            var teacherList = context.Staff.Where(staff => staff.StaffRole.Name == "Lärare").ToList();

            List<string> teacherOptions = new List<string>();
            List<int> teacherIds = new List<int>();

            foreach (var teacher in teacherList)
            {
                teacherOptions.Add($"{teacher.FirstName} {teacher.LastName}");
                teacherIds.Add(teacher.Id);
            }

            int selectedTeacherId = ChooseId("Vilken lärare ska sätta betyget?", teacherOptions, teacherIds);

            // Choosing grade
            var gradeScoreList = context.GradeScores.ToList();
            
            List<string> gradeOptions = new List<string>();
            List<int> gradeScoreIds = new List<int>();

            foreach (var gradeScore in gradeScoreList)
            {
                gradeOptions.Add(gradeScore.Letter);
                gradeScoreIds.Add(gradeScore.Id);
            }

            int selectedGradeScoreId = ChooseId("Vilket betyg ska eleven få?", gradeOptions, gradeScoreIds);

            // Saving new grade
            try
            {
                Grade newGrade = new Grade
                {
                    GradeDate = DateOnly.FromDateTime(DateTime.Today),
                    EnrollmentId = selectedCourse,
                    GradeScoreId = selectedGradeScoreId,
                    StaffId = selectedTeacherId
                };
                context.Grades.Add(newGrade);

                var enrollment = studentCourseList.FirstOrDefault(enrollment => enrollment.Id == selectedCourse);

                if (enrollment != null) 
                {
                    enrollment.IsOngoing = false;
                }

                Console.Clear();
                context.SaveChanges();
                Console.WriteLine("Betyget har sparats!");

            }
            catch (Exception exception)
            {
                Console.Clear();
                ErrorMessage($"Betyget kunde inte sparas: {exception.Message}");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        // 9. Show student information
        static void ShowStudentInformation()
        {
            Console.Clear();
            Console.WriteLine("Hämtar data...");

            using var context = new SchoolDbContext();

            var studentList = context.Students
                .Include(student => student.Class)
                .Include(student => student.Enrollments)
                    .ThenInclude(enrollment => enrollment.Course)
                .Include(student => student.Enrollments)
                    .ThenInclude(enrollment => enrollment.Grades)
                        .ThenInclude(grade => grade.GradeScore)
                .ToList();

            Console.Clear();
            Console.WriteLine("|========= Studentinformation =========|");

            int width = 36;

            foreach (var student in studentList)
            {
                string studentRow = $"{student.FirstName} {student.LastName}. {student.Class.Name}";

                Console.WriteLine($"| {studentRow.PadRight(width)} |");

                if (student.Enrollments.Count == 0)
                {
                    Console.WriteLine($"| {"Går inte i några kurser".PadRight(width)} |");
                }

                foreach (var enrollment in student.Enrollments)
                {

                    var latestGrade = enrollment.Grades
                        .OrderByDescending(grade => grade.Id)
                        .FirstOrDefault();

                    string courseRow;

                    if(latestGrade != null)
                    {
                        courseRow = $"{enrollment.Course.Name}: {latestGrade.GradeScore.Letter}";
                    }
                    else
                    {
                        courseRow = $"{enrollment.Course.Name}: Inget betyg än";
                    }

                    Console.WriteLine($"| {courseRow.PadRight(width)} |");
                }
                Console.WriteLine("|======================================|");
            }

            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn.");
            Console.ReadKey();
        }

        static int ChooseId(string question, List<string> options, List<int> validIds)
        {
            int selectedId = 0;
            bool validInput= false;
            string? errorMessage = null;

            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine(question);


                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                int userInput = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

                if (userInput >= 1 && userInput <= validIds.Count)
                {
                    selectedId = validIds[userInput - 1];
                    validInput = true;
                }
                else
                {
                    errorMessage = "Fel input. Skriv ett giltigt tal.";
                }
            }
            return selectedId;
        }


        static void ErrorMessage(string message)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

    }
}
