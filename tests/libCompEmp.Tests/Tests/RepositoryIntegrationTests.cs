namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullWorkflow_CompaniesAndEmployees_MaintainsConsistentState()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var company1 = repo.AddCompany("Alpha")!;
        var company2 = repo.AddCompany("Beta")!;

        var emp1 = repo.AddEmployee("Alice", company1)!;
        var emp2 = repo.AddEmployee("Bob", company1.Id)!;
        var emp3 = repo.AddEmployee("Charlie", company2)!;

        // Assert
        Assert.Contains(company1, context.Companies);
        Assert.Contains(company2, context.Companies);

        Assert.Equal(company1.Id, emp1.CompanyId);
        Assert.Equal(company1, emp1.Company);
        Assert.Equal(company1.Id, emp2.CompanyId);
        Assert.Equal(company1, emp2.Company);
        Assert.Equal(company2.Id, emp3.CompanyId);
        Assert.Equal(company2, emp3.Company);

        Assert.Equal(company1, repo.GetCompany(company1.Id));
        Assert.Equal(company2, repo.GetCompany(company2.Id));

        Assert.Equal(emp1, repo.GetEmployee(emp1.Id, company1.Id));
        Assert.Equal(emp2, repo.GetEmployee(emp2.Id, company1.Id));
        Assert.Equal(emp3, repo.GetEmployee(emp3.Id, company2.Id));

        var company1Employees = repo.GetEmployees(company1).ToList();
        var company2Employees = repo.GetEmployees(company2).ToList();

        Assert.Equal(2, company1Employees.Count);
        Assert.Contains(emp1, company1Employees);
        Assert.Contains(emp2, company1Employees);

        Assert.Single(company2Employees);
        Assert.Contains(emp3, company2Employees);
    }

    [Fact]
    public void RemoveCompany_CascadesAndDisconnectsAllEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(repo.GetEmployee(emp2.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}
