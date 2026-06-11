namespace Dark_Souls_1_Wiki.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string AuthorNickname { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? BossId { get; set; }
        public Boss? Boss { get; set; }

        public int? WeaponId { get; set; }
        public Weapon? Weapon { get; set; }
        
        public int? ArmorId { get; set; }
        public Armor? Armor { get; set; }
        
        public int? LocationId { get; set; }
        public Location? Location { get; set; }

    }
}