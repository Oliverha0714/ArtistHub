using System.ComponentModel.DataAnnotations;

namespace ArtistHub.Web.Models
{
    public class Artist
    {
        //internal Variables
        public Guid ID { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Please Enter a valid name.")]
        private string? _Name;

        [Url(ErrorMessage = "Bitte mit https:// beginnen.")]
        private string _Link = "";
        private string? _Keywords = "";
        private string? _Description = "";

        //Properties
        public string Name
        {
            get => _Name;
            set => _Name = value.Trim();
        }  
        public string? Link
        {
            get => _Link;
            set => _Link = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
        public string Keywords
        {
            get => _Keywords;
            set => _Keywords = value.Trim() ?? "";
        }
        public string Description
        {
            get => _Description;
            set => _Description = value ?? "";
        }
    }
}
