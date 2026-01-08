namespace Estore.Models
{
    public class ProductImage:Basemodel
    {
        public string ImageUrl { get; set; }
        public int ProductId { get; set; }
        public  Product Product { get; set; }
    }
}
