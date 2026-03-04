using System;
using System.Collections.Generic;
using System.Linq;
using Prototip123.Models;

namespace Prototip123.Data;

public class InMemoryDB
{
    public List<Member> Members { get; } = new();
    public List<Board> Boards { get; } = new();
    public List<WorkItem> WorkItems { get; } = new();

    public InMemoryDB()
    {
        Seed();
    }

    private void Seed()
    {
        var a = new Member { Id = 1, Email = "ivanova@team.io", DisplayName = "Анна Иванова" };
        var b = new Member { Id = 2, Email = "sidorov@team.io", DisplayName = "Игорь Сидоров" };
        Members.AddRange(new[] { a, b });

        Boards.Add(new Board
        {
            Id = 1,
            Title = "Релиз веб‑портала",
            Summary = "Подготовка и запуск нового портала для клиентов.",
            Owner = "Анна Иванова",
            State = BoardState.Active,
            Completion = 55,
            ItemsTotal = 14,
            ItemsDone = 8
        });

        Boards.Add(new Board
        {
            Id = 2,
            Title = "Внутренний инструмент",
            Summary = "Прототип инструмента для команды поддержки.",
            Owner = "Игорь Сидоров",
            State = BoardState.Paused,
            Completion = 20,
            ItemsTotal = 9,
            ItemsDone = 2
        });

        WorkItems.Add(new WorkItem
        {
            Id = 1,
            Caption = "Сверстать дашборд",
            BoardTitle = "Релиз веб‑портала",
            Status = WorkStatus.InProgress,
            Priority = WorkPriority.High,
            DueDate = DateTime.Today.AddDays(2)
        });

        WorkItems.Add(new WorkItem
        {
            Id = 2,
            Caption = "Подготовить чек‑лист",
            BoardTitle = "Внутренний инструмент",
            Status = WorkStatus.Todo,
            Priority = WorkPriority.Medium,
            DueDate = DateTime.Today.AddDays(5)
        });
    }

    public Member? Authenticate(string email, string password)
    {
        if (password != "123")
            return null;

        return Members.FirstOrDefault(m => m.Email == email);
    }
}