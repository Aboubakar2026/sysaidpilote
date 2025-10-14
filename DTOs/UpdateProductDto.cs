namespace ApiProject.DTOs
{
    /// <summary>
    /// DTO pour la mise à jour d'un produit existant.
    /// </summary>
    public class UpdateProductDto
    {
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}