using libCompEmp.Entities;

namespace libCompEmp;

public class Repository : IRepository
{
	private CEFactory? _factory;
	public ApplicationContext Context { get; }

	public Repository(ApplicationContext context)
	{
		Context = context;
	}

	public void FactoryRegistration(CEFactory factory)
	{
		_factory = factory;
	}

	public Company? AddCompany(string companyName)
	{
		if (_factory == null)
			return null;
		
		Company company = _factory.CreateCompany(companyName);
		if (!Context.Companies.Contains(company))
			Context.Companies.Add(company);
		
		return company;
	}

	public int AddCompanies(List<Company> companies)
	{
		ArgumentNullException.ThrowIfNull(companies);
		
		Context.Companies.Clear();

		foreach (var company in companies)
			Context.Companies.Add(company);
		
		return Context.Companies.Count;
	}

	public Company? UpdateCompany(Company company)
	{
		ArgumentNullException.ThrowIfNull(company);
		if (string.IsNullOrWhiteSpace(company.Name))
			throw new ArgumentException("Company name cannot be empty.", nameof(company));
		
		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany == null)
			return null;
		
		ctxCompany.Name = company.Name;
		ctxCompany.Employees.Clear();
		foreach (var employee in company.Employees)
			ctxCompany.Employees.Add(employee);
		
		return ctxCompany;
	}
	
	public void RemoveCompany(Company company)
	{
		if (company is null)
			return;

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany is null)
			return;

		foreach (Employee employee in ctxCompany.Employees)
		{
			employee.Company = null;
			employee.CompanyId = 0;
		}

		ctxCompany.Employees.Clear();
		Context.Companies.Remove(ctxCompany);
	}

	public IEnumerable<Company> GetCompanies()
	{
		return Context.Companies.ToList();
	}

	public Company? GetCompany(int id)
	{
		if (id <= 0)
			return null;

		return Context.Companies.FirstOrDefault(c => c.Id == id);
	}

	// Employees
	public Employee? AddEmployee(string employeeName, Company company)
	{
		if (_factory == null || company is null)
			return null;

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany == null)
			return null;

		Employee? employee = _factory.CreateEmployee(employeeName, ctxCompany);
		if (employee == null)
			return null;

		if (!ctxCompany.Employees.Contains(employee))
			ctxCompany.Employees.Add(employee);
		return employee;
	}

	public Employee? AddEmployee(string employeeName, int companyId)
	{
		if (_factory == null)
			return null;

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == companyId);
		if (ctxCompany == null)
			return null;

		return AddEmployee(employeeName, ctxCompany);
	}

	public int AddEmployees(List<Employee> employees, Company company)
	{
		ArgumentNullException.ThrowIfNull(employees);
		ArgumentNullException.ThrowIfNull(company);

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany == null)
			return 0;

		ctxCompany.Employees.Clear();

		foreach (var employee in employees)
		{
			if (employee == null)
				continue;

			employee.CompanyId = ctxCompany.Id;
			employee.Company = ctxCompany;
			ctxCompany.Employees.Add(employee);
		}

		return ctxCompany.Employees.Count;
	}

	public Employee? UpdateEmployee(Employee employee, Company company)
	{
		ArgumentNullException.ThrowIfNull(employee);
		ArgumentNullException.ThrowIfNull(company);
		if (string.IsNullOrWhiteSpace(employee.Name))
			throw new ArgumentException("Employee name cannot be empty.", nameof(employee));

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany == null)
			return null;

		Employee? ctxEmployee = ctxCompany.Employees.FirstOrDefault(e => e.Id == employee.Id);
		if (ctxEmployee == null)
			return null;

		ctxEmployee.Name = employee.Name;
		ctxEmployee.CompanyId = ctxCompany.Id;
		ctxEmployee.Company = ctxCompany;

		return ctxEmployee;
	}

	public void RemoveEmployee(Employee employee, Company company)
	{
		ArgumentNullException.ThrowIfNull(employee);
		ArgumentNullException.ThrowIfNull(company);

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (ctxCompany == null)
			return;

		Employee? ctxEmployee = ctxCompany.Employees.FirstOrDefault(e => e.Id == employee.Id);
		if (ctxEmployee != null)
		{
			ctxEmployee.Company = null;
			ctxEmployee.CompanyId = 0;
			ctxCompany.Employees.Remove(ctxEmployee);
		}
	}

	public IEnumerable<Employee> GetEmployees(Company company)
	{
		if (company is null)
			return Enumerable.Empty<Employee>();

		Company? ctxCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		return ctxCompany?.Employees.ToList() ?? Enumerable.Empty<Employee>();
	}

	public Employee? GetEmployee(int employeeId, int companyId)
	{
		if (employeeId <= 0 || companyId <= 0)
			return null;

		Company? ctxCompany = GetCompany(companyId);
		return ctxCompany?.Employees.FirstOrDefault(e => e.Id == employeeId);
	}
}