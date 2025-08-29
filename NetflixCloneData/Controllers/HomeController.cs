//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using NetflixCloneData.Data;
//using NetflixCloneData.Entities;
//using NetflixCloneData.Model;
//using NetflixCloneData.Models;
//using NetflixCloneData.Services;
//using System.Net;

//namespace NetflixCloneData.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class HomeController : Controller
//    {


//        private readonly ITmdbService _tmdbService;

//        public HomeController(ITmdbService tmdbService)
//        {
//            _tmdbService = tmdbService;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetMovie()
//        {

//            var result = await _tmdbService.GetMovieData();
//            return Ok(result);
//        }


//        //[HttpPost("Add")]
//        //public async Task<IActionResult> AddData(MovieViewModel data)
//        //{
//        //    var result = await _tmdbService.AddMovieData(data);
//        //    return Ok(result);
//        //}




//        [HttpPost("Add")]
//        public async Task<IActionResult> AddMovie([FromForm] MovieDto dto)
//        {
//            string imagePath = null;

//            if (dto.Image != null && dto.Image.Length > 0)
//            {
//                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploades");
//                Directory.CreateDirectory(uploadsFolder);

//                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
//                var filePath = Path.Combine(uploadsFolder, fileName);

//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await dto.Image.CopyToAsync(stream);
//                }
//                // store relative path for DB
//                imagePath = $"/Uploades/{fileName}";
//            }


//            await _tmdbService.AddMovieData(dto.Title, dto.Genre, dto.ReleasedYear, dto.Rating, dto.Description, imagePath);

//            return Ok(new { message = "Movie added successfully" });
//        }





//        [HttpDelete("delete/{id}")]
//        public async Task<IActionResult> Delete(int id) 
//        {

//            var result = await _tmdbService.DeleteMovieData(id);

//                return Ok(result);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetMovieById(int id)
//        {
//            var movie = await _tmdbService.GetMovieById(id);

//            if (movie == null)
//                return NotFound();

//            return Ok(movie);
//        }


//        [HttpPut("edit/{id}")]
//        public async Task<IActionResult> UpdateData( int id , [FromBody] MovieViewModel data)
//        {
//            if (data == null || id != data.Id)
//                return BadRequest("Invalid data");
//            var result = await _tmdbService.UpdateMovieData(data);

//            return Ok(result);
//        }

//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetflixCloneData.Data;
using NetflixCloneData.Model;
using NetflixCloneData.Models;
using NetflixCloneData.Services;
using System.Net;

namespace NetflixCloneData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        private readonly ITmdbService _tmdbService;

        public HomeController(ITmdbService tmdbService)
        {
            _tmdbService = tmdbService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMovie()
        {
            var result = await _tmdbService.GetMovieData();
            return Ok(result);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddMovie([FromForm] MovieDto dto)
        {
            string imagePath = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploades");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }
                // store relative path for DB
                imagePath = $"https://localhost:7210/Uploades/{fileName}";
            }
        

            await _tmdbService.AddMovieData(dto.Title, dto.Genre, dto.ReleasedYear, dto.Rating, dto.Description, imagePath);

            return Ok(new { message = "Movie added successfully" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _tmdbService.DeleteMovieData(id);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _tmdbService.GetMovieById(id);

            if (movie == null || !movie.Any())
                return NotFound();

            return Ok(movie);
        }
       
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> UpdateMovie(int id, [FromForm] MovieDto dto)
        {
            var existingMovies = await _tmdbService.GetMovieById(id);
            if (existingMovies == null || !existingMovies.Any())
                return NotFound();

            var existing = existingMovies.First();

            string imagePath = existing.ImageUrl; 

            if (dto.Image != null && dto.Image.Length > 0)
            {
               
                if (!string.IsNullOrEmpty(imagePath))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), imagePath.Replace("https://localhost:7210/", "Uploades"));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploades");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                imagePath = $"https://localhost:7210/Uploades/{fileName}";
            }
           
            

            var model = new MovieViewModel
            {
                Id = id,
                Title = dto.Title ?? existing.Title,
                Genre = dto.Genre ?? existing.Genre,
                ReleasedYear = dto.ReleasedYear,
                Rating = dto.Rating ,
                Description = dto.Description ?? existing.Description,
                ImageUrl = imagePath
            };

            var result = await _tmdbService.UpdateMovieData(model);

            return Ok(result);
        }

    }
}