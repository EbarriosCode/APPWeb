namespace Music.App.Models.Albums
{
    public class CreateAlbumRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public int GenreId { get; set; } = 1;
        public int Year { get; set; } = DateTime.Now.Year;
    }
}
