namespace Dark_Souls_1_Wiki.Models
{
    public class Weapon
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;            // e.g. "Zweihander"
        public string Type { get; set; } = string.Empty;            // e.g., Straight Sword, Greatsword
        public string Damage { get; set; } = string.Empty;          // damage type/numbers
        public string Description { get; set; } = string.Empty;     // lore/info
        public string ImageUrl { get; set; } = string.Empty;        // image


        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public List<Review>? Reviews { get; set; }
    }
}