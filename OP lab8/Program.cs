using HrDepartment.Domain;

namespace HrDepartment.ConsoleApp
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            try
            {
                HrService hrService = new HrService();

                Department itDepartment = new Department("IT-відділ");
                Department accountingDepartment = new Department("Бухгалтерія");

                hrService.AddDepartment(itDepartment);
                hrService.AddDepartment(accountingDepartment);

                Position developer = new Position("Програміст", 160, 40000);
                Position analyst = new Position("Аналітик", 150, 36000);
                Position accountant = new Position("Бухгалтер", 170, 30000);
                Position manager = new Position("Менеджер проєкту", 180, 50000);
                Position tester = new Position("Тестувальник", 160, 32000);
                Position recruiter = new Position("Рекрутер", 155, 28000);

                hrService.AddPosition(developer);
                hrService.AddPosition(analyst);
                hrService.AddPosition(accountant);
                hrService.AddPosition(manager);
                hrService.AddPosition(tester);
                hrService.AddPosition(recruiter);

                Project crm = new Project("CRM System", 250000);
                Project hrm = new Project("HRM Platform", 180000);
                Project webPortal = new Project("Web Portal", 120000);

                hrService.AddProject(crm);
                hrService.AddProject(hrm);
                hrService.AddProject(webPortal);

                Employee employee1 = new Employee(
                    "Іван",
                    "Петренко",
                    new PayrollAccount("UA1001"),
                    new EmployeeFile("FILE-001", "Старший спеціаліст"),
                    itDepartment,
                    developer,
                    5);

                Employee employee2 = new Employee(
                    "Марія",
                    "Коваль",
                    new PayrollAccount("UA1002"),
                    new EmployeeFile("FILE-002", "Працює з 2021 року"),
                    itDepartment,
                    analyst,
                    4);

                Employee employee3 = new Employee(
                    "Олена",
                    "Сидоренко",
                    new PayrollAccount("UA1003"),
                    new EmployeeFile("FILE-003", "Відповідальна за звітність"),
                    accountingDepartment,
                    accountant,
                    7);

                Employee employee4 = new Employee(
                    "Андрій",
                    "Мельник",
                    new PayrollAccount("UA1004"),
                    new EmployeeFile("FILE-004", "Керує командою"),
                    itDepartment,
                    manager,
                    8);

                hrService.AddEmployee(employee1);
                hrService.AddEmployee(employee2);
                hrService.AddEmployee(employee3);
                hrService.AddEmployee(employee4);

                hrService.AssignEmployeeToProject(employee1, crm);
                hrService.AssignEmployeeToProject(employee1, webPortal);
                hrService.AssignEmployeeToProject(employee2, hrm);
                hrService.AssignEmployeeToProject(employee4, crm);
                hrService.AssignEmployeeToProject(employee4, hrm);

                Console.WriteLine("=== Дані конкретного працівника ===");
                Console.WriteLine(hrService.GetEmployeeByAccount("UA1001").GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Проєкти працівника Івана Петренка ===");
                foreach (Project project in hrService.GetEmployeeByAccount("UA1001").Projects)
                {
                    Console.WriteLine(project.GetInfo());
                }

                Console.WriteLine();
                Console.WriteLine("=== Список усіх працівників, відсортований по імені ===");
                PrintEmployees(hrService.GetEmployeesSortedByFirstName());

                Console.WriteLine();
                Console.WriteLine("=== Список усіх працівників, відсортований по прізвищу ===");
                PrintEmployees(hrService.GetEmployeesSortedByLastName());

                Console.WriteLine();
                Console.WriteLine("=== Список усіх працівників, відсортований по зарплаті ===");
                PrintEmployees(hrService.GetEmployeesSortedBySalary());

                Console.WriteLine();
                Console.WriteLine("=== Працівники IT-відділу ===");
                PrintEmployees(hrService.GetEmployeesByDepartment("IT-відділ"));

                Console.WriteLine();
                Console.WriteLine("=== Працівники IT-відділу, відсортовані по посаді ===");
                PrintEmployees(hrService.GetDepartmentEmployeesSortedByPosition("IT-відділ"));

                Console.WriteLine();
                Console.WriteLine("=== Працівники IT-відділу, відсортовані по сумарній вартості проєктів ===");
                PrintEmployees(hrService.GetDepartmentEmployeesSortedByProjectBudget("IT-відділ"));

                Console.WriteLine();
                Console.WriteLine("=== 5 найбільш привабливих посад ===");
                foreach (Position position in hrService.GetTop5AttractivePositions())
                {
                    Console.WriteLine($"{position.GetInfo()}, Коефіцієнт: {position.GetAttractivenessRatio():F2}");
                }

                Console.WriteLine();
                Console.WriteLine("=== Найприбутковіший працівник на посаді 'Програміст' ===");
                Employee bestDeveloper = hrService.GetMostProfitableEmployeeByPosition("Програміст");
                Console.WriteLine($"{bestDeveloper.GetInfo()}, Коефіцієнт: {bestDeveloper.GetProfitabilityRatio():F8}");

                Console.WriteLine();
                Console.WriteLine("=== Пошук працівників за ключовим словом 'Іван' ===");
                PrintEmployees(hrService.SearchEmployees("Іван"));

                Console.WriteLine();
                Console.WriteLine("=== Пошук проєктів за ключовим словом 'HR' ===");
                foreach (Project project in hrService.SearchProjects("HR"))
                {
                    Console.WriteLine(project.GetInfo());
                }

                Console.WriteLine();
                Console.WriteLine("=== Пошук по всіх даних за ключовим словом 'IT' ===");
                foreach (string item in hrService.SearchEverywhere("IT"))
                {
                    Console.WriteLine(item);
                }

                Console.WriteLine();
                Console.WriteLine("=== Дані підрозділу ===");
                Console.WriteLine(hrService.GetDepartmentByName("IT-відділ").GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Зміна стажу працівника ===");
                hrService.UpdateEmployee("UA1001", 10);
                Console.WriteLine(hrService.GetEmployeeByAccount("UA1001").GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Зміна назви підрозділу ===");
                accountingDepartment.ChangeName("Фінансовий відділ");
                Console.WriteLine(hrService.GetDepartmentByName("Фінансовий відділ").GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Зміна даних посади ===");
                analyst.ChangeData("Бізнес-аналітик", 155, 38000);
                Console.WriteLine(analyst.GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Зміна даних працівника напряму через клас Employee ===");
                employee2.ChangePosition(tester);
                employee2.ChangeDepartment(itDepartment);
                employee2.ChangeWorkExperience(6);
                Console.WriteLine(employee2.GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Розширений пошук працівника ===");
                SearchCriteria criteria = new SearchCriteria
                {
                    LastName = "Петренко",
                    AccountNumber = "UA1001"
                };

                Employee foundEmployee = hrService.AdvancedSearchEmployee(criteria);
                Console.WriteLine(foundEmployee.GetInfo());

                Console.WriteLine();
                Console.WriteLine("=== Видалення працівника ===");
                hrService.RemoveEmployee("UA1003");
                PrintEmployees(hrService.GetEmployeesSortedByLastName());
            }
            catch (Exception exception)
            {
                Console.WriteLine("Помилка: " + exception.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }

        private static void PrintEmployees(IEnumerable<Employee> employees)
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine(employee.GetInfo());
            }
        }
    }
}