using System;

namespace Repository_DBFirst.Models
{
    public class Note
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public string title { get; set; }
        public string content { get; set; }
        public DateTime created_at { get; set; }
        public DateTime update_at { get; set; }
        public int priority { get; set; }


        public virtual User User { get; set; }
    }
}
