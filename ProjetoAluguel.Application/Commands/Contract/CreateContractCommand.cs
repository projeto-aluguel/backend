using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class CreateContractCommand : ICommand<Guid>
    {
        public Guid PropertyId { get; set; }
        public Guid TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public int ContractTime { get; set; } // em meses
        public decimal MonthlyRent { get; set; }
        public decimal DepositAmount { get; set; }
        public bool IsActive { get; set; } = false;
        public int Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public CreateContractCommand() { }
    }
}
