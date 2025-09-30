namespace ProjetoAluguel.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando uma entidade não é encontrada
    /// </summary>
    public class EntityNotFoundException : DomainException
    {
        public EntityNotFoundException(string entityName, Guid id)
            : base($"{entityName} com ID '{id}' não foi encontrado(a).")
        {
            EntityName = entityName;
            EntityId = id;
        }

        public EntityNotFoundException(string entityName, string identifier)
            : base($"{entityName} com identificador '{identifier}' não foi encontrado(a).")
        {
            EntityName = entityName;
            Identifier = identifier;
        }

        public string EntityName { get; }
        public Guid? EntityId { get; }
        public string? Identifier { get; }
    }
}
