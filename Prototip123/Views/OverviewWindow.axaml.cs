using Avalonia.Controls;
using Prototip123.Data;
using Prototip123.Models;
using Prototip123.ViewModels;

namespace Prototip123;

public partial class OverviewWindow : Window
{
    private readonly InMemoryDB _store;
    private readonly Member _member;

    public OverviewWindow(InMemoryDB store, Member member)
    {
        InitializeComponent();
        _store = store;
        _member = member;

        DataContext = new OverviewScreenViewModel(_store, _member, OpenBoards);
    }

    private void OpenBoards()
    {
        var boardsWindow = new BoardsWindow(_store, _member);
        boardsWindow.Show();
    }
}