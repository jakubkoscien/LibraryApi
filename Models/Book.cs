using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;

namespace LibraryApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)] 
        public string Title { get; set; }
        [Required] 
        [StringLength(100)]
        public string Author { get; set; }
        [Required]
        public bool IsRead { get; set; }
        [Range(1, 6)]
        public int? Rating { get; set; }
        [DataType(DataType.Date)] 
        public DateTime CreateDate { get; set; }
        [DataType(DataType.Date)] 
        public DateTime? UpdateDate { get; set; }
    }
}
