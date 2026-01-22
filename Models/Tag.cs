using System;

namespace Repository_DBFirst.Models
{
    public class Tag
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public string name { get; set; }
        public DateTime created_at { get; set; }

        public virtual User User { get; set; }
    }
}
