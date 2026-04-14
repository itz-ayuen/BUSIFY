namespace BUSIFY.Models
{
    public class Routes
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}