using System.ComponentModel.DataAnnotations;

namespace Projeto_JS.Models
{
    public class Contact
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Title { get; set; }
        public string Company { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public List<string> Interests { get; set; } = new List<string>();

        public string Comments { get; set; }
    }
}
