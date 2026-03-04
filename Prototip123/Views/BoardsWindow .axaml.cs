using Avalonia.Controls;
using Prototip123.Data;
using Prototip123.Models;
using Prototip123.ViewModels;

namespace Prototip123;

public partial class BoardsWindow : Window
{
    private readonly InMemoryDB _store;
    private readonly Member _member;

    public BoardsWindow(InMemoryDB store, Member member)
    {
        InitializeComponent();
        _store = store;
        _member = member;

        DataContext = new BoardsScreenViewModel(_store, _member, Close);
    }
}