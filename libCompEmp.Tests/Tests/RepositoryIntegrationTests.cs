using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CreateCompaniesAndEmployees_WorksCorrectly()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var tech = repo.AddCompany("TechCorp");
        var soft = repo.AddCompany("SoftStudio");

        var ivan = repo.AddEmployee("Иван", tech!);
        var maria = repo.AddEmployee("Мария", tech);
        var alex = repo.AddEmployee("Алекс", soft!);

        // Assert
        Assert.Equal(2, repo.GetCompanies().Count());
        Assert.Equal(2, tech!.Employees.Count);
        Assert.Equal(1, soft!.Employees.Count);

        Assert.Equal(1, ivan!.Id);
        Assert.Equal(2, maria!.Id);
        Assert.Equal(1, alex!.Id); // ID unique within company

        Assert.Same(tech, ivan.Company);
        Assert.Same(soft, alex.Company);

        var found = repo.GetEmployee(2, tech.Id);
        Assert.NotNull(found);
        Assert.Equal("Мария", found.Name);
    }

    [Fact]
    public void RemoveCompany_BreaksEmployeeLinks()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("ToDelete");
        var emp = repo.AddEmployee("Worker", company!);
        var empId = emp!.Id;
        var companyId = company.Id;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(companyId));
        Assert.Null(repo.GetEmployee(empId, companyId));
        Assert.Null(emp.Company);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void CompanyConstructor_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Company("", 1));
        Assert.Throws<ArgumentException>(() => new Company("   ", 1));
        Assert.Throws<ArgumentException>(() => new Company(null!, 1));
    }

    [Fact]
    public void EmployeeConstructor_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Employee("", 1, 1));
        Assert.Throws<ArgumentException>(() => new Employee("   ", 1, 1));
    }

    [Fact]
    public void EmployeeConstructor_NullCompany_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Employee("Name", 1, null!));
    }
}
