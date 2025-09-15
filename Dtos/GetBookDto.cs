namespace LibraryApi.Dtos
{
    public class GetBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsRead { get; set; }
        public int Rating { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
