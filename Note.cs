namespace Lab12_Proga;

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty; 
    public DateTimeOffset CreatedAt { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}