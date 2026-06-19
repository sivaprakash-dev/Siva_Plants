using System.ComponentModel.DataAnnotations;

namespace Siva_Plants.Models
{
    public class Plant
    {

        [Key]public int Id { get; set; }
        public string? Email { get; set; }

        public int Password { get; set; }

    }
}
