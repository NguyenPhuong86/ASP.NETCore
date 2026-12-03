using System.ComponentModel.DataAnnotations;

namespace Bai7_MovieEFCore.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        public int GenreId { get; set; }
        //Navigation property
        public Genre? Genre { get; set; }

    }
}
