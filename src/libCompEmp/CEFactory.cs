using libCompEmp.Entities;

namespace libCompEmp;

public class CEFactory : IDisposable
{
	private readonly Repository _repo;
	private bool _disposed;
	
	public CEFactory(Repository repo)
	{
		_repo = repo;
		_disposed = false;
	}

	public void Dispose()
	{
		if (_disposed)
			return;
		
		_disposed = true;
		GC.SuppressFinalize(this);
	}

	public Company CreateCompany(string companyName)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		int newId = _repo.Context.Companies.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
		
		Company company = new Company(companyName, newId);
		_repo.Context.Companies.Add(company);
		return company;
	}

	public Employee? CreateEmployee(string employeeName, int companyId)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		Company? company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
		if (company is null)
			return null;

		return CreateEmployee(employeeName, company);
	}

	public Employee? CreateEmployee(string employeeName, Company company)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		if (company is null || string.IsNullOrWhiteSpace(employeeName))
			return null;
		
		int newId = company.Employees.Select(e => e.Id).DefaultIfEmpty(0).Max() + 1;
		Employee employee = new Employee(employeeName, newId, company);
		company.Employees.Add(employee);
		
		return employee;
	}
}