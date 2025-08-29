using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Category
    {
        [Key]
        public int Id { get;set; }
        [Required]
        [Display(Name="Category Name")]
        [MaxLength(30)]
        public string Name { get; set; }
        [Display(Name = "Display Order")]
        [Range(1, 9999, ErrorMessage = "Display Order must be in 1 - 9999")]
        public int DisplayOrder { get; set; }
    }
}
