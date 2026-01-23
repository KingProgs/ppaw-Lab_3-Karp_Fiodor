using System;
using NivelAccesDate_DBFirst;

namespace TestORM_SchemaFirst
{
    class Program
    {
        static void Main()
        {
            try
            {
                var usersAcc = new UsersAccessor();
                var notesAcc = new NotesAccessor();

                Console.WriteLine("== USERS ==");
                var allUsers = usersAcc.GetAllUsers();
                foreach (var u in allUsers)
                    Console.WriteLine($"{u.id} | {u.email} | {u.role}");

                if (allUsers.Count > 0)
                {
                    Console.WriteLine("\n== NOTES (first user) ==");
                    var firstUserId = allUsers[0].id;

                    var notes = notesAcc.GetNotesByUserId(firstUserId);
                    foreach (var n in notes)
                        Console.WriteLine($"{n.id} | {n.title} | {n.created_at}");
                }

                Console.WriteLine("\nDone.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            Console.ReadKey();
        }
    }
}
