namespace ProjetoAluguel.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando um documento (CPF/CNPJ) é inválido
    /// </summary>
    public class InvalidDocumentException : DomainException
    {
        public InvalidDocumentException(string document)
            : base($"O documento '{document}' é inválido.")
        {
            Document = document;
        }

        public string Document { get; }
    }
}
