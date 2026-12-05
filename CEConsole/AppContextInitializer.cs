using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static (ApplicationContext Context, Repository Repository, CEFactory Factory) Initialize()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        return (context, repository, factory);
    }
}
