namespace ProjetoAluguel.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando o período do contrato é inválido
    /// </summary>
    public class InvalidContractPeriodException : DomainException
    {
        public InvalidContractPeriodException(int minimumMonths = 6)
            : base($"O contrato deve ter período mínimo de {minimumMonths} meses.")
        {
            MinimumMonths = minimumMonths;
        }

        public int MinimumMonths { get; }
    }
}
