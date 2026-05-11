
namespace MediaProduction.Models
{
    public class Project
    {
        public int Proj_ID { get; set; }
        public string Title { get; set; }
        public decimal Budget { get; set; }
        public DateTime Deadline { get; set; }
    }
}