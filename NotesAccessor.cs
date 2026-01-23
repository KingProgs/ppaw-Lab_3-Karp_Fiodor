using System.Collections.Generic;
using System.Linq;
using Repository_DBFirst;
using Repository_DBFirst.Models;

namespace NivelAccesDate_DBFirst
{
    public class NotesAccessor
    {
        public List<Note> GetNotesByUserId(int userId)
        {
            using (var ctx = new LinkNoteDbContext())
            {
                return ctx.Notes
                    .Where(n => n.user_id == userId)
                    .OrderByDescending(n => n.created_at)
                    .ToList();
            }
        }
    }
}
