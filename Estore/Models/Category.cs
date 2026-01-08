namespace Estore.Models
{
    public class Category:Basemodel
    {
        public string Name { get; set; }
        public ICollection<Product> Product { get; set; }
    }
}
