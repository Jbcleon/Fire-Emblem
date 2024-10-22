namespace Fire_Emblem_View;

public class View
{
    private readonly AbstractView _view;

    private View(AbstractView newView)
    {
        _view = newView;
    }

    public static View BuildConsoleView()
        => new View(new ConsoleView());

    public static View BuildTestingView(string pathTestScript)
        => new View(new TestingView(pathTestScript));

    public static View BuildManualTestingView(string pathTestScript)
        => new View(new ManualTestingView(pathTestScript));

    public string ReadLine() => _view.ReadLine();

    public void WriteLine(string message)
    {
        _view.WriteLine(message);
    }

    public string[] GetScript()
        => _view.GetScript();
}