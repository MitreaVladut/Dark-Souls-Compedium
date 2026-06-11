namespace Dark_Souls_1_Wiki.Models
{
    public class Armor
    {
        public int Id { get; set; } // Primery key
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int Weight { get; set; }
        public string Location { get; set; } = string.Empty;

        public List<Review>? Reviews { get; set; }
    }
}