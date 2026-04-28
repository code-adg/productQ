using System.Text.Json.Serialization;

namespace Assignment_1.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }

        [JsonIgnore]
        public ICollection<Products>? Product { get; set; }
    }
}