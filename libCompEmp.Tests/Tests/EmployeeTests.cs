using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private (Repository repo, ApplicationContext context) CreateReadyRepo()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, context);
    }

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
    public void AddEmployee_ByCompanyObject_CreatesEmployee()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("TechCorp");

        // Act
        var emp = repo.AddEmployee("Иван", company!);

        // Assert
        Assert.NotNull(emp);
        Assert.Equal(1, emp.Id);
        Assert.Equal("Иван", emp.Name);
        Assert.Equal(company.Id, emp.CompanyId);
        Assert.Same(company, emp.Company);
        Assert.Contains(emp, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesEmployee()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("SoftStudio");

        // Act
        var emp = repo.AddEmployee("Мария", company!.Id);

        // Assert
        Assert.NotNull(emp);
        Assert.Equal(1, emp.Id);
        Assert.Equal(company.Id, emp.CompanyId);
    }

    [Fact]
    public void AddMultipleEmployees_IdsAreSequentialWithinCompany()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");

        // Act
        var e1 = repo.AddEmployee("Emp1", company!);
        var e2 = repo.AddEmployee("Emp2", company);
        var e3 = repo.AddEmployee("Emp3", company);

        // Assert
        Assert.Equal(1, e1!.Id);
        Assert.Equal(2, e2!.Id);
        Assert.Equal(3, e3!.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployeesOfCompany()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");
        repo.AddEmployee("A", company!);
        repo.AddEmployee("B", company);

        // Act
        var employees = repo.GetEmployees(company!).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_ByValidIds_ReturnsEmployee()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");
        var emp = repo.AddEmployee("Иван", company!);

        // Act
        var found = repo.GetEmployee(emp!.Id, company.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Иван", found.Name);
    }

    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");
        repo.AddEmployee("Иван", company!);

        // Act & Assert
        Assert.Null(repo.GetEmployee(999, company.Id));
        Assert.Null(repo.GetEmployee(1, 999));
        Assert.Null(repo.GetEmployee(0, company.Id));
        Assert.Null(repo.GetEmployee(1, 0));
    }

    [Fact]
    public void UpdateEmployee_Valid_UpdatesName()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");
        var emp = repo.AddEmployee("OldName", company!);

        // Act
        emp!.Name = "NewName";
        var updated = repo.UpdateEmployee(emp, company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("NewName", updated.Name);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        // Arrange
        var (repo, _) = CreateReadyRepo();
        var company = repo.AddCompany("Company");
        var emp = repo.AddEmployee("ToDelete", company!);
        var empId = emp!.Id;

        // Act
        repo.RemoveEmployee(emp, company);

        // Assert
        Assert.Null(repo.GetEmployee(empId, company.Id));
        Assert.Empty(company.Employees);
    }
}
