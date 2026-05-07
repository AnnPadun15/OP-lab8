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
            return FirstName + " " + LastName;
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
            return "Посада: " + Title +
                   ", Годин/місяць: " + WorkingHoursPerMonth +
                   ", Зарплата: " + Salary;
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
            return "Підрозділ: " + Name + ", Працівників: " + _employees.Count;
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
            return "Проєкт: " + Name +
                   ", Бюджет: " + Budget +
                   ", Учасників: " + _participants.Count;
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
            if (payrollAccount == null)
            {
                throw new ArgumentNullException(nameof(payrollAccount));
            }

            if (employeeFile == null)
            {
                throw new ArgumentNullException(nameof(employeeFile));
            }

            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            if (position == null)
            {
                throw new ArgumentNullException(nameof(position));
            }

            if (workExperienceYears < 0)
            {
                throw new ArgumentException("Стаж не може бути від'ємним.");
            }

            PayrollAccount = payrollAccount;
            EmployeeFile = employeeFile;
            Department = department;
            Position = position;
            WorkExperienceYears = workExperienceYears;
            _projects = new List<Project>();
        }

        public void ChangePosition(Position position)
        {
            if (position == null)
            {
                throw new ArgumentNullException(nameof(position));
            }

            Position = position;
        }

        public void ChangeDepartment(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            Department = department;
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
            decimal total = 0;

            foreach (Project project in _projects)
            {
                total += project.Budget;
            }

            return total;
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
            return "Працівник: " + GetFullName() +
                   ", Посада: " + Position.Title +
                   ", Підрозділ: " + Department.Name +
                   ", Рахунок: " + PayrollAccount.AccountNumber +
                   ", Стаж: " + WorkExperienceYears;
        }
    }

    public class SearchCriteria
    {
        public string LastName { get; set; }
        public string AccountNumber { get; set; }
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

            foreach (Department item in _departments)
            {
                if (item.Name.Equals(department.Name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Підрозділ з такою назвою вже існує.");
                }
            }

            _departments.Add(department);
        }

        public void AddPosition(Position position)
        {
            if (position == null)
            {
                throw new ArgumentNullException(nameof(position));
            }

            foreach (Position item in _positions)
            {
                if (item.Title.Equals(position.Title, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Посада з такою назвою вже існує.");
                }
            }

            _positions.Add(position);
        }

        public void AddProject(Project project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            foreach (Project item in _projects)
            {
                if (item.Name.Equals(project.Name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Проєкт з такою назвою вже існує.");
                }
            }

            _projects.Add(project);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            foreach (Employee item in _employees)
            {
                if (item.PayrollAccount.AccountNumber.Equals(
                    employee.PayrollAccount.AccountNumber,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Працівник з таким номером рахунку вже існує.");
                }
            }

            _employees.Add(employee);
            employee.Department.AddEmployee(employee);
        }

        public void RemoveEmployee(string accountNumber)
        {
            Employee employee = GetEmployeeByAccount(accountNumber);

            employee.Department.RemoveEmployee(employee);

            List<Project> projectsToRemove = new List<Project>();

            foreach (Project project in employee.Projects)
            {
                projectsToRemove.Add(project);
            }

            foreach (Project project in projectsToRemove)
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

            foreach (Employee item in _employees)
            {
                if (item.PayrollAccount.AccountNumber.Equals(
                    normalizedAccountNumber,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            throw new InvalidOperationException("Працівника не знайдено.");
        }

        public List<Employee> GetEmployeesSortedByFirstName()
        {
            List<Employee> result = new List<Employee>(_employees);

            result.Sort(delegate (Employee a, Employee b)
            {
                return a.FirstName.CompareTo(b.FirstName);
            });

            return result;
        }

        public List<Employee> GetEmployeesSortedByLastName()
        {
            List<Employee> result = new List<Employee>(_employees);

            result.Sort(delegate (Employee a, Employee b)
            {
                return a.LastName.CompareTo(b.LastName);
            });

            return result;
        }

        public List<Employee> GetEmployeesSortedBySalary()
        {
            List<Employee> result = new List<Employee>(_employees);

            result.Sort(delegate (Employee a, Employee b)
            {
                return b.Position.Salary.CompareTo(a.Position.Salary);
            });

            return result;
        }

        public List<Employee> GetEmployeesByDepartment(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            string normalizedDepartmentName = departmentName.Trim();

            foreach (Department department in _departments)
            {
                if (department.Name.Equals(
                    normalizedDepartmentName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    List<Employee> result = new List<Employee>();

                    foreach (Employee employee in department.Employees)
                    {
                        result.Add(employee);
                    }

                    return result;
                }
            }

            throw new InvalidOperationException("Підрозділ не знайдено.");
        }

        public List<Employee> GetDepartmentEmployeesSortedByPosition(string departmentName)
        {
            List<Employee> result = GetEmployeesByDepartment(departmentName);

            result.Sort(delegate (Employee a, Employee b)
            {
                return a.Position.Title.CompareTo(b.Position.Title);
            });

            return result;
        }

        public List<Employee> GetDepartmentEmployeesSortedByProjectBudget(string departmentName)
        {
            List<Employee> result = GetEmployeesByDepartment(departmentName);

            result.Sort(delegate (Employee a, Employee b)
            {
                return b.GetTotalProjectsBudget().CompareTo(a.GetTotalProjectsBudget());
            });

            return result;
        }

        public List<Position> GetTop5AttractivePositions()
        {
            List<Position> sortedPositions = new List<Position>(_positions);

            sortedPositions.Sort(delegate (Position a, Position b)
            {
                return b.GetAttractivenessRatio().CompareTo(a.GetAttractivenessRatio());
            });

            List<Position> result = new List<Position>();

            int count = 0;

            foreach (Position position in sortedPositions)
            {
                if (count >= 5)
                {
                    break;
                }

                result.Add(position);
                count++;
            }

            return result;
        }

        public Employee GetMostProfitableEmployeeByPosition(string positionTitle)
        {
            if (string.IsNullOrWhiteSpace(positionTitle))
            {
                throw new ArgumentException("Назва посади не може бути порожньою.");
            }

            string normalizedPositionTitle = positionTitle.Trim();

            List<Employee> employeesByPosition = new List<Employee>();

            foreach (Employee item in _employees)
            {
                if (item.Position.Title.Equals(
                    normalizedPositionTitle,
                    StringComparison.OrdinalIgnoreCase))
                {
                    employeesByPosition.Add(item);
                }
            }

            if (employeesByPosition.Count == 0)
            {
                throw new InvalidOperationException("На цій посаді працівників не знайдено.");
            }

            employeesByPosition.Sort(delegate (Employee a, Employee b)
            {
                return b.GetProfitabilityRatio().CompareTo(a.GetProfitabilityRatio());
            });

            return employeesByPosition[0];
        }

        public List<Employee> SearchEmployees(string keyword)
        {
            List<Employee> result = new List<Employee>();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string value = keyword.Trim().ToLower();

            foreach (Employee item in _employees)
            {
                if (item.FirstName.ToLower().Contains(value) ||
                    item.LastName.ToLower().Contains(value) ||
                    item.Position.Title.ToLower().Contains(value) ||
                    item.Department.Name.ToLower().Contains(value) ||
                    item.PayrollAccount.AccountNumber.ToLower().Contains(value))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<Project> SearchProjects(string keyword)
        {
            List<Project> result = new List<Project>();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string value = keyword.Trim().ToLower();

            foreach (Project item in _projects)
            {
                if (item.Name.ToLower().Contains(value))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<string> SearchEverywhere(string keyword)
        {
            List<string> result = new List<string>();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string normalizedKeyword = keyword.Trim();

            List<Employee> foundEmployees = SearchEmployees(normalizedKeyword);

            foreach (Employee employee in foundEmployees)
            {
                result.Add("Працівник: " + employee.GetFullName());
            }

            List<Project> foundProjects = SearchProjects(normalizedKeyword);

            foreach (Project project in foundProjects)
            {
                result.Add("Проєкт: " + project.Name);
            }

            foreach (Position position in _positions)
            {
                if (position.Title.IndexOf(
                    normalizedKeyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add("Посада: " + position.Title);
                }
            }

            foreach (Department department in _departments)
            {
                if (department.Name.IndexOf(
                    normalizedKeyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add("Підрозділ: " + department.Name);
                }
            }

            return result;
        }

        public Employee AdvancedSearchEmployee(SearchCriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            foreach (Employee item in _employees)
            {
                bool lastNameMatches = string.IsNullOrWhiteSpace(criteria.LastName) ||
                    item.LastName.Equals(criteria.LastName.Trim(), StringComparison.OrdinalIgnoreCase);

                bool accountMatches = string.IsNullOrWhiteSpace(criteria.AccountNumber) ||
                    item.PayrollAccount.AccountNumber.Equals(
                        criteria.AccountNumber.Trim(),
                        StringComparison.OrdinalIgnoreCase);

                if (lastNameMatches && accountMatches)
                {
                    return item;
                }
            }

            throw new InvalidOperationException("Працівника за вказаними критеріями не знайдено.");
        }

        public Department GetDepartmentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва підрозділу не може бути порожньою.");
            }

            string normalizedName = name.Trim();

            foreach (Department department in _departments)
            {
                if (department.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase))
                {
                    return department;
                }
            }

            throw new InvalidOperationException("Підрозділ не знайдено.");
        }

        public void UpdateEmployee(string accountNumber, int newExperience)
        {
            Employee employee = GetEmployeeByAccount(accountNumber);
            employee.ChangeWorkExperience(newExperience);
        }
    }
}
