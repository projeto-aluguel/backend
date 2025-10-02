namespace ProjetoAluguel.Domain.DTOs
{
    public class AddressDTO
    {
        public string Street { get; set; }
        public int? Number { get; set; } // Nullable para permitir S/N (sem número)
        public string District { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Complement { get; set; }
    }
}
