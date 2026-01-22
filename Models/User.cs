using System.Collections.Generic;

namespace Repository_DBFirst.Models
{
    public class User
    {
        public int id { get; set; }
        public string email { get; set; }
        public string password_hash { get; set; }
        public string role { get; set; }
        public int plan_id { get; set; }
        public bool is_blocked { get; set; }



        public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
