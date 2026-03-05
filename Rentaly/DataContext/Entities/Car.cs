namespace Rentaly.DataContext.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public int Doors { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
