namespace Vegs.DTO
{

    public record ProductRes
   (
        Guid id,
       string name,
       string ImageUrl,
       string type,
       decimal price,
       int Quantity
     );
}
