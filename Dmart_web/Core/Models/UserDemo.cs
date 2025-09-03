using System.ComponentModel.DataAnnotations.Schema;

namespace Dmart_web.Core.Models
{
    [Table("UserDemo")]
    public class UserDemo
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

    }
}
