using Microsoft.EntityFrameworkCore;

namespace Lab12_Proga;

public class CrudNote
{
    public static async Task<Note> AddNote(int userId, string title, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var note = new Note
        {
            UserId = userId,
            Title = title,
            CreatedAt = DateTimeOffset.Now
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
        return note;
    }

    public static async Task<List<Note>> GetNotes(string? search = null, int? userId = null, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var query = db.Notes.Include(n => n.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => EF.Functions.Like(x.Title, $"%{search}%"));

        if (userId.HasValue)
            query = query.Where(n => n.UserId == userId.Value);

        return await query.ToListAsync(ct);
    }

    public static async Task<Note?> GetNoteById(int id, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        return await db.Notes
            .Include(n => n.User)
            .FirstOrDefaultAsync(n => n.Id == id, ct);
    }

    public static async Task<bool> EditNote(int id, string newTitle, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var note = await db.Notes.FindAsync([id], ct);
        if (note == null) return false;

        note.Title = newTitle;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public static async Task<bool> RemoveNote(int id, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var note = await db.Notes.FindAsync([id], ct);
        if (note == null) return false;

        db.Notes.Remove(note);
        await db.SaveChangesAsync(ct);
        return true;
    }
}