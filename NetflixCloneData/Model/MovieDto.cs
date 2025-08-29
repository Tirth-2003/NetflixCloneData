using Microsoft.AspNetCore.Http;

namespace NetflixCloneData.Model
{
    public class MovieDto
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int ReleasedYear { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        //public string ImageUrl { get; set; }
    }
}