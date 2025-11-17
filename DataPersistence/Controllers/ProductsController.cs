using ControllerBasedAPI.Response;
using DataPersistence.Controct;
using DataPersistence.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Threading.Tasks;

namespace ControllerBasedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductRepository repo) : ControllerBase
    {
      
        [HttpGet("{productId:int}")]
        public async Task<ActionResult<ProductResponse>> GetProductById(int productId)
        {
            var product=await repo.GetProductByIdAsync(productId);

            if(product == null)
                return NotFound();
            return Ok(ProductResponse.FromModel(product));
        }
    }
}
