namespace Vegs.Models.Entities
{
    public abstract class BaseEntities
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
