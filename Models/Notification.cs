using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace instaloop.Models
{
    public class Notification
    {
        public User User { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid? PostId { get; set; }
    }
}
