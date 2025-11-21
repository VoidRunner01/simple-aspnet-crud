using System.ComponentModel.DataAnnotations;

namespace simple_aspnet_crud.Models
{
   
        public class Product
        {
        [Key]
            public int Id { get; set; }
        [Required]
        public string Name { get; set; }
       
        public string Description { get; set; }
            public decimal Price { get; set; }
            public DateTime CreatedDate { get; set; } = DateTime.Now;
        }
    
}
