using System;
using System.Collections.ObjectModel;
using System.Linq;
using Prototip123.Data;
using Prototip123.Models;

namespace Prototip123.ViewModels;

public class OverviewScreenViewModel : ViewModelBase
{
    private readonly InMemoryDB _store;
    private readonly Member _member;
    private readonly Action _openBoards;

    public OverviewScreenViewModel(InMemoryDB store, Member member, Action openBoards)
    {
        _store = store;
        _member = member;
        _openBoards = openBoards;

        Greeting = $"Привет, {member.DisplayName}";
        TotalBoards = _store.Boards.Count;
        ActiveBoards = _store.Boards.Count(b => b.State == BoardState.Active);
        MyItemsCount = _store.WorkItems.Count(w => w.BoardTitle != null); // можно уточнить
        RecentBoards = new ObservableCollection<Board>(_store.Boards.Take(5));

        OpenBoardsCommand = new ActionCommand(() => _openBoards());
    }

    private string _greeting = "";
    public string Greeting
    {
        get => _greeting;
        set => SetField(ref _greeting, value);
    }

    public int TotalBoards { get; }
    public int ActiveBoards { get; }
    public int MyItemsCount { get; }

    public ObservableCollection<Board> RecentBoards { get; }

    public ActionCommand OpenBoardsCommand { get; }
}