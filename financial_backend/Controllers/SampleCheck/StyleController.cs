using garmentsiq.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers.SampleCheck
{
    [ApiController]
    [Route("api/[controller]")]
    public class StyleController : ControllerBase
    {
        private readonly IStyleService _istyleService;
        public StyleController(IStyleService styleService)
        {
            _istyleService = styleService;
        }
        [HttpGet("StyleList")]
        public async Task<IActionResult> StyleList(string? Style, DateTime? PcdFrom, DateTime? PcdTo)
        {
            
            var Data =await _istyleService.GetStyleList(Style, PcdFrom, PcdTo);
            if (Data == null) { 
                return NotFound();
            }
            return Ok(Data);
        }
        [HttpGet("Info")]
        public async Task<IActionResult> StyleInfo(string OCBID)
        {
            var Data = await _istyleService.GetStyleInfo(OCBID);
            if (Data == null) 
                return NotFound();
            else
                return Ok(Data);
        }

    }
}
