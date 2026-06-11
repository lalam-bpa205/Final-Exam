using FinalExam.Models.Base;

namespace FinalExam.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public Category Category { get; set; }
        public int CategoryId {  get; set; }
    }
}
