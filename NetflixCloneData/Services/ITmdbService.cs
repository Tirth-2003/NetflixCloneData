
using Microsoft.AspNetCore.Mvc;
using NetflixCloneData.Model;

namespace NetflixCloneData.Services
{
    public interface ITmdbService
    {
        Task<List<Models.Movie>> GetMovieData();
        //Task<IEnumerable<Models.Movie>> AddMovieData(MovieViewModel model);
        Task<IEnumerable<Models.Movie>> AddMovieData(string? title, string genre, int releasedYear, decimal rating, string description, string imageUrl);

        //Task<IEnumerable<Models.Movie>> DeleteMovieData() ;
        Task<IEnumerable<Models.Movie>> DeleteMovieData(int id );
        Task<IEnumerable<Models.Movie>> UpdateMovieData(MovieViewModel dto);
        Task<IEnumerable<Models.Movie>> GetMovieById(int id);
        //Task UpdateMovieData(MovieDto dto);
        //Task<IEnumerable<Models.Movie>> AddMovieData(string title, string genre, int year, decimal rating, string description, string image);
    }
}