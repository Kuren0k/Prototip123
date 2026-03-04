using Avalonia.Controls;
using Prototip123.Data;
using Prototip123.ViewModels;

namespace Prototip123;

public partial class SignInWindow : Window
{
    private readonly InMemoryDB _store;

    public SignInWindow()
    {
        InitializeComponent();

        _store = new InMemoryDB();

        DataContext = new SignInViewModel(_store, async member =>
        {
            var overview = new OverviewWindow(_store, member);
            overview.Show();

            Close();
            await System.Threading.Tasks.Task.CompletedTask;
        });
    }
}