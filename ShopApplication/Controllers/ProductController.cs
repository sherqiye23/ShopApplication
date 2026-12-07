using Service.Services;
using Service.Services.IServices;

namespace ShopApplication.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;

        public ProductController()
        {
            _productService = new ProductService();
        }
    }
}
