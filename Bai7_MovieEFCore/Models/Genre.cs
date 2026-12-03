using System.ComponentModel.DataAnnotations;

namespace Bai7_MovieEFCore.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }=string.Empty;
        //Navigation property
        public ICollection<Movie>? Movies { get; set; }


    }
}
