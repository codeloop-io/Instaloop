using Supabase.Postgrest.Attributes;
using Supabase;
using System;

namespace instaloop.Models
{
    [Table("likes")]
    public class Like : SupabaseModel
    {
        [PrimaryKey("like_id", false)]
        public Guid LikeId { get; set; }

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Reference(typeof(User))]
        public User User { get; set; }
    }
}