using Lab12_Proga;

await using var db = new AppDbContext();
await db.Database.EnsureCreatedAsync();

while (true)
{
    Console.WriteLine("\n╔════════════════════════════════╗");
    Console.WriteLine("║       ЗАМЕТКИ v2.0            ║");
    Console.WriteLine("╠════════════════════════════════╣");
    Console.WriteLine("║ 1. Создать пользователя       ║");
    Console.WriteLine("║ 2. Список пользователей       ║");
    Console.WriteLine("║ 3. Добавить заметку           ║");
    Console.WriteLine("║ 4. Все заметки                ║");
    Console.WriteLine("║ 5. Заметки пользователя       ║");
    Console.WriteLine("║ 6. Изменить заметку           ║");
    Console.WriteLine("║ 7. Удалить заметку            ║");
    Console.WriteLine("║ 8. Удалить пользователя       ║");
    Console.WriteLine("║ 0. Выход                     ║");
    Console.WriteLine("╚════════════════════════════════╝");
    Console.Write("Выберите пункт: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            Console.Write("Имя пользователя: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ошибка: имя не может быть пустым");
                break;
            }
            var newUser = await CrudUsers.AddUser(name);
            Console.WriteLine($"✓ Пользователь создан: ID={newUser.Id}, Имя={newUser.FullName}");
            break;

        case "2":
            var users = await CrudUsers.GetAllUsers();
            if (users.Count == 0)
                Console.WriteLine("Нет пользователей");
            else
            {
                Console.WriteLine("Список пользователей:");
                foreach (var u in users)
                    Console.WriteLine($"   [{u.Id}] {u.FullName}");
            }
            break;

        case "3":
            var allUsers = await CrudUsers.GetAllUsers();
            if (allUsers.Count == 0)
            {
                Console.WriteLine("Сначала создайте пользователя");
                break;
            }
            Console.WriteLine("Выберите пользователя:");
            foreach (var u in allUsers)
                Console.WriteLine($"   {u.Id}. {u.FullName}");
            Console.Write("ID пользователя: ");
            if (!int.TryParse(Console.ReadLine(), out var uid))
            {
                Console.WriteLine("Неверный ID");
                break;
            }
            var userExists = await CrudUsers.GetUserById(uid);
            if (userExists == null)
            {
                Console.WriteLine("Пользователь не найден");
                break;
            }
            Console.Write("Текст заметки: ");
            var title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Текст не может быть пустым");
                break;
            }
            var newNote = await CrudNote.AddNote(uid, title);
            Console.WriteLine($"✓ Заметка добавлена: ID={newNote.Id}");
            break;

        case "4":
            var allNotes = await CrudNote.GetNotes();
            if (allNotes.Count == 0)
                Console.WriteLine("Нет заметок");
            else
            {
                Console.WriteLine("Все заметки:");
                foreach (var n in allNotes)
                    Console.WriteLine($"   [{n.Id}] {n.Title} (автор: {n.User?.FullName ?? "? "})");
            }
            break;

        case "5":
            var userList = await CrudUsers.GetAllUsers();
            if (userList.Count == 0)
            {
                Console.WriteLine("Нет пользователей");
                break;
            }
            Console.WriteLine("Выберите пользователя:");
            foreach (var u in userList)
                Console.WriteLine($"   {u.Id}. {u.FullName}");
            Console.Write("ID пользователя: ");
            if (!int.TryParse(Console.ReadLine(), out var filterId))
            {
                Console.WriteLine("Неверный ID");
                break;
            }
            var selectedUser = await CrudUsers.GetUserById(filterId);
            if (selectedUser == null)
            {
                Console.WriteLine("Пользователь не найден");
                break;
            }
            var userNotes = await CrudNote.GetNotes(userId: filterId);
            Console.WriteLine($"Заметки пользователя {selectedUser.FullName}:");
            if (userNotes.Count == 0)
                Console.WriteLine("   (нет заметок)");
            else
                foreach (var n in userNotes)
                    Console.WriteLine($"   [{n.Id}] {n.Title} ({n.CreatedAt:dd.MM.yyyy})");
            break;

        case "6":
            Console.Write("ID заметки для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out var editId))
            {
                Console.WriteLine("Неверный ID");
                break;
            }
            var noteToEdit = await CrudNote.GetNoteById(editId);
            if (noteToEdit == null)
            {
                Console.WriteLine("Заметка не найдена");
                break;
            }
            Console.Write("Новый текст: ");
            var newTitle = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                Console.WriteLine("Текст не может быть пустым");
                break;
            }
            var updated = await CrudNote.EditNote(editId, newTitle);
            Console.WriteLine(updated ? "✓ Заметка обновлена" : "Ошибка при обновлении");
            break;

        case "7":
            Console.Write("ID заметки для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out var deleteId))
            {
                Console.WriteLine("Неверный ID");
                break;
            }
            var deleted = await CrudNote.RemoveNote(deleteId);
            Console.WriteLine(deleted ? "✓ Заметка удалена" : "Заметка не найдена");
            break;

        case "8":
            Console.Write("ID пользователя для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out var deleteUserId))
            {
                Console.WriteLine("Неверный ID");
                break;
            }
            var userDeleted = await CrudUsers.DeleteUser(deleteUserId);
            Console.WriteLine(userDeleted ? "✓ Пользователь удален (заметки тоже)" : "Пользователь не найден");
            break;

        case "0":
            Console.WriteLine("До свидания!");
            return;

        default:
            Console.WriteLine("Неверный пункт. Попробуйте снова.");
            break;
    }
}