namespace ProjetoAluguel.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando tenta criar um usuário com documento duplicado
    /// </summary>
    public class DuplicateDocumentException : DomainException
    {
        public DuplicateDocumentException(string document)
            : base($"Já existe um usuário cadastrado com o documento '{document}'.")
        {
            Document = document;
        }

        public string Document { get; }
    }
}
