using Supabase.Postgrest.Attributes;
using Supabase;
using System;

namespace instaloop.Models
{
    [Table("comments")]
    public class Comment : SupabaseModel
    {
        [PrimaryKey("comment_id", false)]
        public Guid CommentId { get; set; }

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("content")]
        public string Content { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Reference(typeof(User))]
        public User User { get; set; }

       
    }
}