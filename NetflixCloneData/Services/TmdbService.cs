using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NetflixCloneData.Data;
using NetflixCloneData.Model;
using NetflixCloneData.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NetflixCloneData.Services
{
    public class TmdbService : ITmdbService
    {

        private readonly CloneContext _context;


        public TmdbService(CloneContext context, IConfiguration configuration)
        {

            _context = context;
        }
        //get all data
        public async Task<List<Models.Movie>> GetMovieData()
        {

            var Data = await _context.Movies.FromSqlRaw("GetData").ToListAsync();
            return Data;

        }

        
        //insert new movie data
        public async Task<IEnumerable<Models.Movie>> AddMovieData(string? title, string genre, int releasedYear, decimal rating, string description, string imageUrl)
        {

            var Title = new SqlParameter("@title", SqlDbType.VarChar, 100) { Value = title ?? (object)DBNull.Value };
            var Genre = new SqlParameter("@genre", SqlDbType.VarChar, 100) { Value = genre ?? (object)DBNull.Value };
            var Year = new SqlParameter("@releasedyear", SqlDbType.Int) { Value = releasedYear };
            var rate = new SqlParameter("@rating", SqlDbType.Decimal) { Value = rating };
            var Description = new SqlParameter("@description", SqlDbType.VarChar, 100) { Value = description ?? (object)DBNull.Value };
            var image = new SqlParameter("@imageurl", SqlDbType.NVarChar, 100) { Value = imageUrl ?? (object)DBNull.Value };
           

            var item = await _context.Movies
                .FromSqlRaw("EXEC AddData @title, @genre, @releasedyear, @rating, @description, @imageurl", Title, Genre, Year, rate, Description, image)
                .ToListAsync();

            return item;
        }

        //delete data
        public async Task<IEnumerable<Models.Movie>> DeleteMovieData(int id) {
            var data = new SqlParameter("@id", SqlDbType.Int) {  Value = id};

            var item = await _context.Movies.FromSqlRaw("EXEC DeleteData @id", data).ToListAsync();
            return item;
        }

        //update data   
        //public async Task<IEnumerable<Models.Movie>> UpdateMovieData(MovieViewModel dto)
        //{

        //    var Id = new SqlParameter("@id", SqlDbType.Int) { Value = dto.Id };
        //    var Title = new SqlParameter("@title", SqlDbType.VarChar, 100) { Value = dto.Title ?? (object)DBNull.Value };
        //    var Genre = new SqlParameter("@genre", SqlDbType.VarChar, 100) { Value = dto.Genre ?? (object)DBNull.Value };
        //    var Year = new SqlParameter("@releasedyear", SqlDbType.Int) { Value = dto.ReleasedYear };
        //    var rate = new SqlParameter("@rating", SqlDbType.Decimal) { Value = dto.Rating};
        //    var Description = new SqlParameter("@description", SqlDbType.VarChar, 100) { Value = dto.Description ?? (object)DBNull.Value };
        //    var image = new SqlParameter("@imageurl", SqlDbType.NVarChar, 100) { Value = dto.ImageUrl ?? (object)DBNull.Value };

        //    var item = await _context.Movies
        //        .FromSqlRaw("EXEC UpdateData @id, @title, @genre, @releasedyear, @rating, @description, @imageurl", Id, Title, Genre, Year, rate, Description, image)
        //        .ToListAsync();
        //    return item;
        //}


        public async Task<IEnumerable<Models.Movie>> GetMovieById(int id)
        {
            var data = new SqlParameter("@id", SqlDbType.Int) { Value = id };

            // Run stored procedure
            var result = await _context.Movies
                .FromSqlRaw("EXEC getMovieById @id", data)
                .ToListAsync();

            return result;
        }
        public async Task<IEnumerable<Models.Movie>> UpdateMovieData(MovieViewModel dto)
        {
            var Id = new SqlParameter("@id", SqlDbType.Int) { Value = dto.Id };
            var Title = new SqlParameter("@title", SqlDbType.VarChar, 100) { Value = dto.Title ?? (object)DBNull.Value };
            var Genre = new SqlParameter("@genre", SqlDbType.VarChar, 100) { Value = dto.Genre ?? (object)DBNull.Value };
            var Year = new SqlParameter("@releasedyear", SqlDbType.Int) { Value = dto.ReleasedYear > 0 ? dto.ReleasedYear : (object)DBNull.Value };
            var rate = new SqlParameter("@rating", SqlDbType.Decimal) { Value = dto.Rating >= 0 && dto.Rating <= 10 ? dto.Rating : (object)DBNull.Value };
            var Description = new SqlParameter("@description", SqlDbType.VarChar, 100) { Value = dto.Description ?? (object)DBNull.Value };
            var image = new SqlParameter("@imageurl", SqlDbType.NVarChar, 100) { Value = dto.ImageUrl ?? (object)DBNull.Value };

            var item = await _context.Movies
                .FromSqlRaw("EXEC UpdateData @id, @title, @genre, @releasedyear, @rating, @description, @imageurl",
                    Id, Title, Genre, Year, rate, Description, image)
                .ToListAsync();
            return item;
        }
    }
}
