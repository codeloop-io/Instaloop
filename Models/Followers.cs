using Supabase.Postgrest.Attributes;
using Supabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop.Models
{
    [Table("followers")]
    public class Followers : SupabaseModel
    {
        [PrimaryKey("follower_id", false)]
        public Guid FollowerId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("follower_user_id")]
        public Guid FollowerUserId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("follower_user")]
        public User FollowerUser { get; set; }
    }
}
