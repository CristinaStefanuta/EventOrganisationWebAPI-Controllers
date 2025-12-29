using EventOrgMobileApp.Data;

namespace EventOrgMobileApp;

public partial class App : Application
{
    public static EventTasksDatabase Database { get; private set; }
    public App()
    {
        InitializeComponent();
        Database = new EventTasksDatabase(new RestService());
        MainPage = new NavigationPage(new ListEntryPage());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}