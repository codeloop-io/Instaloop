using Supabase.Postgrest.Attributes;
using Supabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop.Models
{
    [Table("posts")]
    public class Post : SupabaseModel
    {
        [PrimaryKey("post_id", false)]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("content")]
        public string Content { get; set; }

        [Column("media_url")]
        public string MediaUrl { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Reference(typeof(User))]
        public User User { get; set; }
    }
}
