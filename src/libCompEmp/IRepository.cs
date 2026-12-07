using libCompEmp.Entities;

namespace libCompEmp;

public interface IRepository
{
	ApplicationContext Context { get; }
	
	// Companies
	Company? AddCompany(string companyName);
	int AddCompanies(List<Company> companies);
	Company? UpdateCompany(Company company);
	void RemoveCompany(Company company);
	IEnumerable<Company> GetCompanies();
	Company? GetCompany(int id);
	
	// Employees
	Employee? AddEmployee(string employeeName, Company company);
	Employee? AddEmployee(string employeeName, int companyId);
	int AddEmployees(List<Employee> employees, Company company);
	Employee? UpdateEmployee(Employee employee, Company company);
	void RemoveEmployee(Employee employee, Company company);
	IEnumerable<Employee> GetEmployees(Company company);
	Employee? GetEmployee(int employeeId, int companyId);
}