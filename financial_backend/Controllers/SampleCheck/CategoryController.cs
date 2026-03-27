using garmentsiq.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers.SampleCheck
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _icategoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _icategoryService = categoryService;    
        }

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            var Data = await _icategoryService.AllCategoryList();
            if(Data== null) 
                return NotFound();
            return Ok(Data);
        }
    }
}
