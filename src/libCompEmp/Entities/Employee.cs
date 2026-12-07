namespace libCompEmp.Entities;

public class Employee
{
	public int Id { get; private set; }
	public string Name { get; set; }
	public int CompanyId { get; set; }
	public Company? Company { get; set; }

	public Employee(string name, int id, int companyId)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("Name cannot be null or empty.", nameof(name));
		
		Id = id;
		Name = name;
		CompanyId = companyId;
	}

	public Employee(string name, int id, Company company)
	{
		ArgumentNullException.ThrowIfNull(company);
		
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("Name cannot be null or empty.", nameof(name));
		
		Id = id;
		Name = name;
		CompanyId = company.Id;
		Company = company;
	}
}