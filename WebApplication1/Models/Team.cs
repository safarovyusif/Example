using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Team:BaseEntity
    {
        [Required]
        public string Image { get; set; }
        [Required]
        [MaxLength(20)]

        public string Job { get; set; }

        [Required]
        [MaxLength(30)]
        public string Name { get; set; }
        [Required]
        [MaxLength(70)]
        public string Description { get; set; }
    }
}
