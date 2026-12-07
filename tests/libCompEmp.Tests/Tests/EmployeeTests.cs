using libCompEmp.Entities;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);
        context.Companies.Add(company);

        // Act
        var result = repo.AddEmployee("Ivan", company);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        // Act
        var employee = repo.AddEmployee("Ivan", company);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        // Act
        var employee = repo.AddEmployee("Petrov", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_MultipleEmployees_AssignsSequentialIds()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        // Act
        var emp1 = repo.AddEmployee("Ivan", company);
        var emp2 = repo.AddEmployee("Petrov", company);

        // Assert
        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);
    }

    [Fact]
    public void GetEmployees_ForCompany_ReturnsAllCompanyEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("Ivan", company);
        repo.AddEmployee("Petrov", company);

        // Act
        var employees = repo.GetEmployees(company).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_WithValidIds_ReturnsEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act
        var result = repo.GetEmployee(employee.Id, company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee, result);
    }

    [Fact]
    public void GetEmployee_WithInvalidIds_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act
        var resultInvalidEmployee = repo.GetEmployee(0, company.Id);
        var resultInvalidCompany = repo.GetEmployee(employee.Id, 0);
        var resultBothNegative = repo.GetEmployee(-1, -1);

        // Assert
        Assert.Null(resultInvalidEmployee);
        Assert.Null(resultInvalidCompany);
        Assert.Null(resultBothNegative);
    }

    [Fact]
    public void UpdateEmployee_WithValidData_UpdatesNameAndKeepsId()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Old Name", company)!;
        var updatedEmployee = new Employee("New Name", employee.Id, company);

        // Act
        var result = repo.UpdateEmployee(updatedEmployee, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal("New Name", result.Name);
    }

    [Fact]
    public void RemoveEmployee_WhenExists_RemovesFromCompanyCollection()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.DoesNotContain(employee, company.Employees);
        Assert.Null(repo.GetEmployee(employee.Id, company.Id));
    }
}
