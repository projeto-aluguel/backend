namespace ProjetoAluguel.Domain.Entities
{
    public class PropertyImages
    {
        public Guid Id { get; set; }
        public Guid PropertyId { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public PropertyImages() { }
    }
}
