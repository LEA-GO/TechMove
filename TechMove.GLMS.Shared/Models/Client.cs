using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TechMove.GLMS.Shared.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string ContactDetails { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Region { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
