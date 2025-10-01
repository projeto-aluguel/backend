using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Domain.DTOs
{
    public class ContactDTO
    {
        public ContactTypeEnum ContactType { get; set; }
        public string ContactValue { get; set; }
    }
}
