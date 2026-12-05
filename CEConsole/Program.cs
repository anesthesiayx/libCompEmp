using CEConsole;
using libCompEmp;

var (context, repository, factory) = AppContextInitializer.Initialize();

try
{
    var menu = new Menu(repository, context);
    menu.Run();
}
finally
{
    factory.Dispose();
    context.Dispose();
}
