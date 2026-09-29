using System.ComponentModel.DataAnnotations;

namespace TeduMicroservices.IDP.Infrastructure.Domains;

public abstract class EntityBase<TKey> : IEntityBase<TKey>
{
    [Key]
    public TKey Id { get; set; }
}