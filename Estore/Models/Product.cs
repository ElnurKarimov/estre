namespace Estore.Models
{
    public class Product:Basemodel
    {
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
         public  Category Category { get; set; }
        public int CategoryId { get; set; }
        public ICollection<ProductImage> Images { get; set; }
    }
}
