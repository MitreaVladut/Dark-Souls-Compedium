namespace Dark_Souls_1_Wiki.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string KeyFeatures { get; set; } = string.Empty;
        public string ConnectedTo { get; set; } = string.Empty;

        public List<Boss>? Bosses { get; set; }

        public List<Review>? Reviews { get; set; }
    }
}