using Supabase.Postgrest.Attributes;
using Supabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop.Models
{
    [Table("stories")]
    public class Story : SupabaseModel
    {
        [PrimaryKey("story_id", false)]
        public Guid StoryId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("media_url")]
        public string MediaUrl { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Reference(typeof(User))]
        public User User { get; set; }
    }
}
