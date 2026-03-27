using garmentsiq.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace garmentsiq.Controllers.SampleCheck
{
    [ApiController]
    [Route("api/[controller]")]
    public class InfoController : Controller
    {
        private readonly IInfoService _iInfoService;
        public InfoController(IInfoService infoService)
        {
            _iInfoService = infoService;
        }
        [HttpGet("BomDetails")]
        public async Task<IActionResult> BOMDetails(string? OCBID)
        {
            if (OCBID == null)
                return BadRequest();
            var Data = await _iInfoService.GetBomInfosAsync(OCBID) ;
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet("Bom")]
        public async Task<IActionResult> Bom(string? OCBID)
        {
            if (OCBID == null)
                return BadRequest();
            var Data = await _iInfoService.GetBomAsync(OCBID);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }

        [HttpGet("Image")]
        public async Task<IActionResult> Image(string? OCBID)
        {
            if (OCBID == null)
                return BadRequest();
            var Data = await _iInfoService.GetImageNameAsync(OCBID);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet("PO")]
        public async Task<IActionResult> PO (string OCBID)
        {
            if (OCBID == null)
                return BadRequest();
            var Data = await _iInfoService.GetPOAsync(OCBID);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }

        [HttpGet("Consumption")]
        public async Task<IActionResult> Consumption(string OCBID)
        {
            if (OCBID == null)
                return BadRequest();
            var Data = await _iInfoService.GetConsumptionAsync(OCBID);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }

    }
}
