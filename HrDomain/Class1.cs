namespace HrDepartment.Domain
{
    public interface IPrintable
    {
        string GetInfo();
    }

    public abstract class Person
    {
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }

        protected Person(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("Ім'я не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Прізвище не може бути порожнім.");
            }

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }

    public class PayrollAccount
    {
        public string AccountNumber { get; }

        public PayrollAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Номер рахунку не може бути порожнім.");
            }

            AccountNumber = accountNumber.Trim();
        }
    }

    public class EmployeeFile
    {
        public string FileNumber { get; }
        public DateTime CreatedAt { get; }
        public string Notes { get; private set; }

        public EmployeeFile(string fileNumber, string notes)
        {
            if (string.IsNullOrWhiteSpace(fileNumber))
            {
                throw new ArgumentException("Номер особової справи не може бути порожнім.");
            }

            FileNumber = fileNumber.Trim();
            Notes = notes ?? string.Empty;
            CreatedAt = DateTime.Now;
        }

        public void UpdateNotes(string notes)
        {
            Notes = notes ?? string.Empty;
        }
    }

    public class Position : IPrintable
    {
        public string Title { get; private set; }
        public int WorkingHoursPerMonth { get; private set; }
        public decimal Salary { get; private set; }

        public Position(string title, int workingHoursPerMonth, decimal salary)
        {
            ChangeData(title, workingHoursPerMonth, salary);
        }

        public void ChangeData(string title, int workingHoursPerMonth, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Назва посади не може бути порожньою.");
            }

            if (workingHoursPerMonth <= 0)
            {
                throw new ArgumentException("Кількість робочих годин має бути більшою за 0.");
            }

            if (salary < 0)
            {
                throw new ArgumentException("Заробітна плата не може бути від'ємною.");
            }

            Title = title.Trim();
            WorkingHoursPerMonth = workingHoursPerMonth;
            Salary = salary;
        }

        public decimal GetAttractivenessRatio()
        {
            return Salary / WorkingHoursPerMonth;
        }

        public string GetInfo()
        {
            return $"Посада: {Title}, Годин/місяць: {WorkingHoursPerMonth}, Зарплата: {Salary}";
        }
    }

    public class Department : IPrintable
    {
        private readonly List<Employee> _employees;

        public string Name { get; private set; }
        public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();

        public Department(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            Name = name.Trim();
            _employees = new List<Employee>();
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            Name = name.Trim();
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            if (_employees.Contains(employee))
            {
                throw new InvalidOperationException("Працівник уже є в цьому підрозділі.");
            }

            _employees.Add(employee);
        }

        public void RemoveEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            _employees.Remove(employee);
        }

        public string GetInfo()
        {
            return $"Підрозділ: {Name}, Працівників: {_employees.Count}";
        }
    }

    public class Project : IPrintable
    {
        private readonly List<Employee> _participants;

        public string Name { get; private set; }
        public decimal Budget { get; private set; }
        public IReadOnlyList<Employee> Participants => _participants.AsReadOnly();

        public Project(string name, decimal budget)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва проєкту не може бути порожньою.");
            }

            if (budget < 0)
            {
                throw new ArgumentException("Вартість проєкту не може бути від'ємною.");
            }

            Name = name.Trim();
            Budget = budget;
            _participants = new List<Employee>();
        }

        public void ChangeData(string name, decimal budget)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва проєкту не може бути порожньою.");
            }

            if (budget < 0)
            {
                throw new ArgumentException("Вартість проєкту не може бути від'ємною.");
            }

            Name = name.Trim();
            Budget = budget;
        }

        public void AddParticipant(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            if (_participants.Contains(employee))
            {
                throw new InvalidOperationException("Працівник уже бере участь у цьому проєкті.");
            }

            _participants.Add(employee);
        }

        public void RemoveParticipant(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            _participants.Remove(employee);
        }

        public string GetInfo()
        {
            return $"Проєкт: {Name}, Бюджет: {Budget}, Учасників: {_participants.Count}";
        }
    }

    public class Employee : Person, IPrintable
    {
        private readonly List<Project> _projects;

        public PayrollAccount PayrollAccount { get; }
        public EmployeeFile EmployeeFile { get; }
        public Department Department { get; private set; }
        public Position Position { get; private set; }
        public int WorkExperienceYears { get; private set; }
        public IReadOnlyList<Project> Projects => _projects.AsReadOnly();

        public Employee(
            string firstName,
            string lastName,
            PayrollAccount payrollAccount,
            EmployeeFile employeeFile,
            Department department,
            Position position,
            int workExperienceYears) : base(firstName, lastName)
        {
            PayrollAccount = payrollAccount ?? throw new ArgumentNullException(nameof(payrollAccount));
            EmployeeFile = employeeFile ?? throw new ArgumentNullException(nameof(employeeFile));
            Department = department ?? throw new ArgumentNullException(nameof(department));
            Position = position ?? throw new ArgumentNullException(nameof(position));

            if (workExperienceYears < 0)
            {
                throw new ArgumentException("Стаж не може бути від'ємним.");
            }

            WorkExperienceYears = workExperienceYears;
            _projects = new List<Project>();
        }

        public void ChangePosition(Position position)
        {
            Position = position ?? throw new ArgumentNullException(nameof(position));
        }

        public void ChangeDepartment(Department department)
        {
            Department = department ?? throw new ArgumentNullException(nameof(department));
        }

        public void ChangeWorkExperience(int years)
        {
            if (years < 0)
            {
                throw new ArgumentException("Стаж не може бути від'ємним.");
            }

            WorkExperienceYears = years;
        }

        public void AddProject(Project project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            if (_projects.Contains(project))
            {
                throw new InvalidOperationException("Проєкт уже додано працівнику.");
            }

            _projects.Add(project);
        }

        public void RemoveProject(Project project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            _projects.Remove(project);
        }

        public decimal GetTotalProjectsBudget()
        {
            return _projects.Sum(project => project.Budget);
        }

        public decimal GetProfitabilityRatio()
        {
            decimal totalBudget = GetTotalProjectsBudget();

            if (totalBudget == 0)
            {
                return 0;
            }

            return WorkExperienceYears / totalBudget;
        }

        public string GetInfo()
        {
            return $"Працівник: {GetFullName()}, Посада: {Position.Title}, Підрозділ: {Department.Name}, Рахунок: {PayrollAccount.AccountNumber}, Стаж: {WorkExperienceYears}";
        }
    }

    public class SearchCriteria
    {
        public string? LastName { get; set; }
        public string? AccountNumber { get; set; }
    }

    public class HrService
    {
        private readonly List<Employee> _employees;
        private readonly List<Department> _departments;
        private readonly List<Position> _positions;
        private readonly List<Project> _projects;

        public HrService()
        {
            _employees = new List<Employee>();
            _departments = new List<Department>();
            _positions = new List<Position>();
            _projects = new List<Project>();
        }

        public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();
        public IReadOnlyList<Department> Departments => _departments.AsReadOnly();
        public IReadOnlyList<Position> Positions => _positions.AsReadOnly();
        public IReadOnlyList<Project> Projects => _projects.AsReadOnly();

        public void AddDepartment(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            if (_departments.Any(item => item.Name.Equals(department.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Підрозділ з такою назвою вже існує.");
            }

            _departments.Add(department);
        }

        public void AddPosition(Position position)
        {
            if (position == null)
            {
                throw new ArgumentNullException(nameof(position));
            }

            if (_positions.Any(item => item.Title.Equals(position.Title, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Посада з такою назвою вже існує.");
            }

            _positions.Add(position);
        }

        public void AddProject(Project project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            if (_projects.Any(item => item.Name.Equals(project.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Проєкт з такою назвою вже існує.");
            }

            _projects.Add(project);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            if (_employees.Any(item => item.PayrollAccount.AccountNumber.Equals(employee.PayrollAccount.AccountNumber, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Працівник з таким номером рахунку вже існує.");
            }

            _employees.Add(employee);
            employee.Department.AddEmployee(employee);
        }

        public void RemoveEmployee(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Номер рахунку не може бути порожнім.");
            }

            string normalizedAccountNumber = accountNumber.Trim();

            Employee? employee = _employees.FirstOrDefault(item =>
                item.PayrollAccount.AccountNumber.Equals(normalizedAccountNumber, StringComparison.OrdinalIgnoreCase));

            if (employee == null)
            {
                throw new InvalidOperationException("Працівника не знайдено.");
            }

            employee.Department.RemoveEmployee(employee);

            foreach (Project project in employee.Projects.ToList())
            {
                project.RemoveParticipant(employee);
                employee.RemoveProject(project);
            }

            _employees.Remove(employee);
        }

        public void AssignEmployeeToProject(Employee employee, Project project)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            employee.AddProject(project);
            project.AddParticipant(employee);
        }

        public Employee GetEmployeeByAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Номер рахунку не може бути порожнім.");
            }

            string normalizedAccountNumber = accountNumber.Trim();

            Employee? employee = _employees.FirstOrDefault(item =>
                item.PayrollAccount.AccountNumber.Equals(normalizedAccountNumber, StringComparison.OrdinalIgnoreCase));

            if (employee == null)
            {
                throw new InvalidOperationException("Працівника не знайдено.");
            }

            return employee;
        }

        public List<Employee> GetEmployeesSortedByFirstName()
        {
            return _employees.OrderBy(item => item.FirstName).ToList();
        }

        public List<Employee> GetEmployeesSortedByLastName()
        {
            return _employees.OrderBy(item => item.LastName).ToList();
        }

        public List<Employee> GetEmployeesSortedBySalary()
        {
            return _employees.OrderByDescending(item => item.Position.Salary).ToList();
        }

        public List<Employee> GetEmployeesByDepartment(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            string normalizedDepartmentName = departmentName.Trim();

            Department? department = _departments.FirstOrDefault(item =>
                item.Name.Equals(normalizedDepartmentName, StringComparison.OrdinalIgnoreCase));

            if (department == null)
            {
                throw new InvalidOperationException("Підрозділ не знайдено.");
            }

            return department.Employees.ToList();
        }

        public List<Employee> GetDepartmentEmployeesSortedByPosition(string departmentName)
        {
            return GetEmployeesByDepartment(departmentName)
                .OrderBy(item => item.Position.Title)
                .ToList();
        }

        public List<Employee> GetDepartmentEmployeesSortedByProjectBudget(string departmentName)
        {
            return GetEmployeesByDepartment(departmentName)
                .OrderByDescending(item => item.GetTotalProjectsBudget())
                .ToList();
        }

        public List<Position> GetTop5AttractivePositions()
        {
            return _positions
                .OrderByDescending(item => item.GetAttractivenessRatio())
                .Take(5)
                .ToList();
        }

        public Employee GetMostProfitableEmployeeByPosition(string positionTitle)
        {
            if (string.IsNullOrWhiteSpace(positionTitle))
            {
                throw new ArgumentException("Назва посади не може бути порожньою.");
            }

            string normalizedPositionTitle = positionTitle.Trim();

            List<Employee> employees = _employees
                .Where(item => item.Position.Title.Equals(normalizedPositionTitle, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!employees.Any())
            {
                throw new InvalidOperationException("На цій посаді працівників не знайдено.");
            }

            return employees
                .OrderByDescending(item => item.GetProfitabilityRatio())
                .First();
        }

        public List<Employee> SearchEmployees(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Employee>();
            }

            string value = keyword.Trim().ToLower();

            return _employees.Where(item =>
                    item.FirstName.ToLower().Contains(value) ||
                    item.LastName.ToLower().Contains(value) ||
                    item.Position.Title.ToLower().Contains(value) ||
                    item.Department.Name.ToLower().Contains(value) ||
                    item.PayrollAccount.AccountNumber.ToLower().Contains(value))
                .ToList();
        }

        public List<Project> SearchProjects(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Project>();
            }

            string value = keyword.Trim().ToLower();

            return _projects.Where(item => item.Name.ToLower().Contains(value)).ToList();
        }

        public List<string> SearchEverywhere(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<string>();
            }

            string normalizedKeyword = keyword.Trim();

            List<string> result = new List<string>();

            result.AddRange(SearchEmployees(normalizedKeyword).Select(item => $"Працівник: {item.GetFullName()}"));
            result.AddRange(SearchProjects(normalizedKeyword).Select(item => $"Проєкт: {item.Name}"));
            result.AddRange(_positions
                .Where(item => item.Title.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                .Select(item => $"Посада: {item.Title}"));
            result.AddRange(_departments
                .Where(item => item.Name.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                .Select(item => $"Підрозділ: {item.Name}"));

            return result;
        }

        public Employee AdvancedSearchEmployee(SearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            Employee? employee = _employees.FirstOrDefault(item =>
                (string.IsNullOrWhiteSpace(criteria.LastName) ||
                 item.LastName.Equals(criteria.LastName.Trim(), StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(criteria.AccountNumber) ||
                 item.PayrollAccount.AccountNumber.Equals(criteria.AccountNumber.Trim(), StringComparison.OrdinalIgnoreCase)));

            if (employee == null)
            {
                throw new InvalidOperationException("Працівника за вказаними критеріями не знайдено.");
            }

            return employee;
        }

        public Department GetDepartmentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            string normalizedName = name.Trim();

            Department? department = _departments.FirstOrDefault(d =>
                d.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase));

            if (department == null)
            {
                throw new InvalidOperationException("Підрозділ не знайдено.");
            }

            return department;
        }

        public void UpdateEmployee(string accountNumber, int newExperience)
        {
            Employee employee = GetEmployeeByAccount(accountNumber);
            employee.ChangeWorkExperience(newExperience);
        }
    }
}