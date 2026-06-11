namespace Dark_Souls_1_Wiki.Models
{
    public class Boss
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;            // e.g. "Taurus Demon"
        public string Location { get; set; } = string.Empty;        // boss location
        public string Description { get; set; } = string.Empty;     // lore/tips
        public string ImageUrl { get; set; } = string.Empty;        // image

        public List<Review>? Reviews { get; set; }
    }
}