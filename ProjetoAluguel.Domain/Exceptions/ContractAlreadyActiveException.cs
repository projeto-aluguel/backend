namespace ProjetoAluguel.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando tenta criar um contrato para uma propriedade que já tem contrato ativo
    /// </summary>
    public class ContractAlreadyActiveException : DomainException
    {
        public ContractAlreadyActiveException(Guid propertyId)
            : base($"A propriedade com ID '{propertyId}' já possui um contrato ativo.")
        {
            PropertyId = propertyId;
        }

        public Guid PropertyId { get; }
    }
}
