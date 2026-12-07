using libCompEmp.Entities;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1AndAddsToContext()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test", result.Name);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddCompany_MultipleCompanies_AssignsSequentialIds()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var company1 = repo.AddCompany("Company 1");
        var company2 = repo.AddCompany("Company 2");
        var company3 = repo.AddCompany("Company 3");

        // Assert
        Assert.NotNull(company1);
        Assert.NotNull(company2);
        Assert.NotNull(company3);
        Assert.Equal(1, company1.Id);
        Assert.Equal(2, company2.Id);
        Assert.Equal(3, company3.Id);
    }

    [Fact]
    public void GetCompanies_WhenCompaniesExist_ReturnsAllCompanies()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Company 1");
        repo.AddCompany("Company 2");

        // Act
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(companies);
        Assert.Equal(2, companies.Count);
    }

    [Fact]
    public void GetCompany_WithValidId_ReturnsSameCompany()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        // Act
        var result = repo.GetCompany(company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_WithInvalidId_ReturnsNull(int invalidId)
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");

        // Act
        var result = repo.GetCompany(invalidId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_WithValidData_UpdatesNameAndKeepsId()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Old Name")!;
        var updatedCompany = new Company("New Name", company.Id);

        // Act
        var result = repo.UpdateCompany(updatedCompany);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal("New Name", result.Name);
    }

    [Fact]
    public void RemoveCompany_WithEmployees_RemovesCompanyAndDisconnectsEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("To Remove")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
        Assert.Null(repo.GetCompany(company.Id));
    }
}
