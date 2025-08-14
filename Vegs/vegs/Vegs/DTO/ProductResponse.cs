

namespace Vegs.DTO
{
    public record ProductResponse 
   (
      Guid id,
       string name,
       string ImageUrl,
       string type,
       decimal price,
       int Quantity,
        Guid categoryid
     );
}
