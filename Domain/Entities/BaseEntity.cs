namespace Domain.Entities
{
    public abstract class BaseEntity
    {
        public long Id { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime? Modified_at { get; set; }
        public DateTime? Deleted_at { get; set; }
    }
}
