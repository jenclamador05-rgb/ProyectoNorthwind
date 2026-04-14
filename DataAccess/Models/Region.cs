namespace DataAccess.Models
{
    public partial class Region
    {
        public int RegionID { get; set; }
        public string RegionDescription { get; set; } = null!;

        public virtual ICollection<Territory> Territories { get; set; } = new List<Territory>();
    }
}