using Supabase.Postgrest.Attributes;
using Supabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop.Models
{
    [Table("users")]
    public class User : SupabaseModel
    {
        [PrimaryKey("user_id", false)]
        public Guid UserId { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("bio")]
        public string Bio { get; set; }

        [Column("profile_picture")]
        public string ProfilePicture { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

    }
}
