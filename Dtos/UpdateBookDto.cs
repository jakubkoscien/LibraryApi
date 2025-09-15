using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos
{
    public class UpdateBookDto
    {   
        public bool IsRead { get; set; }
        public int? Rating { get; set; }
    }
}
