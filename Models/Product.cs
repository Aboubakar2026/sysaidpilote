namespace ApiProject.Models
{
    /// <summary>
    /// Représente un produit dans la base de données.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}