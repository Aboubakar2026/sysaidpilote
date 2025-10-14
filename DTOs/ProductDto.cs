namespace ApiProject.DTOs
{
    /// <summary>
    /// DTO pour l'affichage des données d'un produit.
    /// </summary>
    public class ProductDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}