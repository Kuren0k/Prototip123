using System;
using System.Collections.ObjectModel;
using Prototip123.Data;
using Prototip123.Models;

namespace Prototip123.ViewModels;

public class BoardsScreenViewModel: ViewModelBase
{
    private readonly InMemoryDB _store;
    private readonly Member _member;
    private readonly Action _back;

    public BoardsScreenViewModel(InMemoryDB store, Member member, Action back)
    {
        _store = store;
        _member = member;
        _back = back;

        Boards = new ObservableCollection<Board>(_store.Boards);
        BackCommand = new ActionCommand(() => _back());
    }

    public ObservableCollection<Board> Boards { get; }

    public ActionCommand BackCommand { get; }
}