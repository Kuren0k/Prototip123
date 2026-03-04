using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Prototip123.Data;
using Prototip123.Models;

namespace Prototip123.ViewModels;

public class SignInViewModel : ViewModelBase
{
    private readonly InMemoryDB _store;
    private readonly Func<Member, Task> _onSignedIn;

    public SignInViewModel(InMemoryDB store, Func<Member, Task> onSignedIn)
    {
        _store = store;
        _onSignedIn = onSignedIn;
        SignInCommand = new ActionCommand(async () => await SignInAsync(), () => !IsBusy);
    }

    private string _email = "";
    public string Email
    {
        get => _email;
        set => SetField(ref _email, value);
    }

    private string _secret = "";
    public string Secret
    {
        get => _secret;
        set => SetField(ref _secret, value);
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            SetField(ref _isBusy, value);
            (SignInCommand as ActionCommand)?.RaiseCanExecuteChanged();
        }
    }

    private string _hint = "";
    public string Hint
    {
        get => _hint;
        set => SetField(ref _hint, value);
    }

    public ICommand SignInCommand { get; }

    private async Task SignInAsync()
    {
        IsBusy = true;
        Hint = "";
        await Task.Delay(350);

        var member = _store.Authenticate(Email, Secret);
        if (member is null)
        {
            Hint = "Неверные данные входа";
            IsBusy = false;
            return;
        }

        await _onSignedIn(member);
        IsBusy = false;
    }
}