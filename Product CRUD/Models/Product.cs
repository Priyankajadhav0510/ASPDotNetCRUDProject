using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Product_CRUD.Models
{
    public class Product
    {
        [Required]
        public int ProductId {  get; set; }

        [Required]
        public string? ProductName {  get; set; }

        [Required]
        public int CategoryId {  get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

    }
}
