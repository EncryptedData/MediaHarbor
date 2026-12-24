namespace MediaHarbor.Models.Persistence.Abstractions;

public interface INamedPersistenceEntity : IPersistenceEntity
{
    public string Name { get; set; }
}