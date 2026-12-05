using libCompEmp;
using Xunit;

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
    public void AddCompany_WithFactory_CreatesCompanyWithId1()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var company = repo.AddCompany("Test");

        // Assert
        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Equal("Test", company.Name);
        Assert.Contains(company, context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_IdsAreSequential()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var c1 = repo.AddCompany("Company1");
        var c2 = repo.AddCompany("Company2");
        var c3 = repo.AddCompany("Company3");

        // Assert
        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(3, c3!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("A");
        repo.AddCompany("B");

        // Act
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(companies);
        Assert.Equal(2, companies.Count);
    }

    [Fact]
    public void GetCompany_ByValidId_ReturnsCompany()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var created = repo.AddCompany("TechCorp");

        // Act
        var found = repo.GetCompany(created!.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("TechCorp", found.Name);
    }

    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");

        // Act
        var result = repo.GetCompany(999);
        var resultZero = repo.GetCompany(0);
        var resultNeg = repo.GetCompany(-1);

        // Assert
        Assert.Null(result);
        Assert.Null(resultZero);
        Assert.Null(resultNeg);
    }

    [Fact]
    public void UpdateCompany_Valid_UpdatesName()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("OldName");

        // Act
        company!.Name = "NewName";
        var updated = repo.UpdateCompany(company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("NewName", updated.Name);
        Assert.Equal("NewName", repo.GetCompany(company.Id)!.Name);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("ToDelete");
        var id = company!.Id;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(id));
        Assert.Empty(context.Companies);
    }
}
