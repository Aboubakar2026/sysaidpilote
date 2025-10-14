namespace ApiProject.DTOs
{
    /// <summary>
    /// DTO pour la création d'un nouveau produit.
    /// Contient les données nécessaires fournies par le client.
    /// </summary>
    public class CreateProductDto
    {
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}