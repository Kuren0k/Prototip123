namespace Prototip123.Models;

public enum BoardState { Active, Archived, Paused }

public class Board
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Owner { get; set; } = "";
    public BoardState State { get; set; }
    public int Completion { get; set; }
    public int ItemsTotal { get; set; }
    public int ItemsDone { get; set; }
}