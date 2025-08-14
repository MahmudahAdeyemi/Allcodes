namespace Vegs.DTO
{
    public class CategoryProductViewModel
    {
        public string CategoryName { get; set; }
        public IEnumerable<ProductResponse> Products { get; set; }
    }

}
