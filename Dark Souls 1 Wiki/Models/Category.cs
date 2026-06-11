namespace Dark_Souls_1_Wiki.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;    // category name

   
        public List<Weapon>? Weapons { get; set; }          // category can contain multiple weapons
    }
}