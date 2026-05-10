using Microsoft.EntityFrameworkCore;

namespace Lab12_Proga;

public class CrudUsers
{
    public static async Task<User> AddUser(string fullName, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var user = new User { FullName = fullName };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user;
    }

    public static async Task<List<User>> GetAllUsers(CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        return await db.Users.ToListAsync(ct);
    }

    public static async Task<User?> GetUserById(int id, bool loadNotes = false, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var query = db.Users.AsQueryable();
        if (loadNotes)
            query = query.Include(u => u.Notes);
        return await query.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public static async Task<bool> RenameUser(int id, string newFullName, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var user = await db.Users.FindAsync([id], ct);
        if (user == null) return false;

        user.FullName = newFullName;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public static async Task<bool> DeleteUser(int id, CancellationToken ct = default)
    {
        await using var db = new AppDbContext();
        var user = await db.Users.FindAsync([id], ct);
        if (user == null) return false;

        db.Users.Remove(user);
        await db.SaveChangesAsync(ct);
        return true;
    }
}