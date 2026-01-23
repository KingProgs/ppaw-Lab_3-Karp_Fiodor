using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Repository_DBFirst;
using Repository_DBFirst.Models;

namespace NivelAccesDate_DBFirst
{
    public class UsersAccessor
    {
        public List<User> GetAllUsers()
        {
            using (var ctx = new LinkNoteDbContext())
            {
                return ctx.Users.ToList();
            }
        }

        public User GetUserWithNotes(int id)
        {
            using (var ctx = new LinkNoteDbContext())
            {
                return ctx.Users
                    .Include(u => u.Notes)
                    .FirstOrDefault(u => u.id == id);
            }
        }
    }
}
