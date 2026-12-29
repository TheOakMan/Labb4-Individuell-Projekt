using Labb4_Individuell_Projekt.Data;
using Labb4_Individuell_Projekt.Models;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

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
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        errorMessage = "Fel input. Skriv ett tal mellan 0-5";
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
            bool validInput = false;
            int selectedClassId = 0;
            string? errorMessage = null;
            string? socialSecurityNumber = "";

            Console.Clear();
            Console.WriteLine("|==== Lägg till ny elev ====|");

            Console.WriteLine("\nSkriv förnamn");
            string? firstName = Console.ReadLine() ?? "";
            Console.Clear();

            Console.WriteLine("Skriv efternamn");
            string? lastName = Console.ReadLine() ?? "";

            while (socialSecurityNumber.Length != 13)
            {
                Console.Clear();
                Console.WriteLine("Skriv personnummer\nÅÅÅÅMMDD-XXXX");
                socialSecurityNumber = Console.ReadLine() ?? "";
            }
            Console.Clear();
            // Choosing class
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vilken klass ska eleven gå i?");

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
            bool validInput = false;
            decimal salary = 0;
            int selectedDepartmentId = 0;
            int selectedRoleId = 0;
            string? errorMessage = null;
            string? socialSecurityNumber = "";
            DateTime dateOfEmployment = DateTime.MinValue;

            Console.Clear();
            Console.WriteLine("|==== Lägg till ny personal ====|");

            Console.WriteLine("\nSkriv förnamn");
            string? firstName = Console.ReadLine() ?? "";
            Console.Clear();

            Console.WriteLine("Skriv efternamn");
            string? lastName = Console.ReadLine() ?? "";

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
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vilken avdelning ska den anställda jobba i?");

                foreach (var department in departmentList)
                {
                    Console.WriteLine($"{department.Id}. {department.Name}");
                }

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                int userInput = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

                if (departmentList.Any(department => department.Id == userInput))
                {
                    selectedDepartmentId = userInput;
                    validInput = true;
                }
                else
                {
                    errorMessage = "Fel input. Skriv ett giltigt id.";
                }
            }


            validInput = false;
            // Choosing role
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vilken roll ska den anställda ha?");

                foreach (var role in staffRoleList)
                {
                    Console.WriteLine($"{role.Id}. {role.Name}");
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
                    errorMessage = "Fel input. Skriv ett giltigt roll id.";
                }
            }

            validInput = false;
            // Choosing salary
            while (!validInput)
            {
                Console.Clear();
                Console.WriteLine("Vad blir deras lön?");

                
                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                decimal userInput = decimal.TryParse(Console.ReadLine(), out decimal result) ? result : 0;

                if (userInput > 0)
                {
                    salary = userInput;
                    validInput = true;
                }
                else
                {
                    errorMessage = "Fel input. Skriv ett giltigt tal.";
                }
            }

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


                foreach (var option in options)
                {
                    Console.WriteLine(option);
                }

                if (errorMessage != null)
                {
                    ErrorMessage(errorMessage);
                    errorMessage = null;
                }

                int userInput = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

                if (validIds.Contains(userInput))
                {
                    selectedId = userInput;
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
