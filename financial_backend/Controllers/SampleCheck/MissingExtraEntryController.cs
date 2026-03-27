using garmentsiq.Interfaces;
using garmentsiq.Models.EntryModels;
using Microsoft.AspNetCore.Mvc;

namespace garmentsiq.Controllers.SampleCheck
{
    [ApiController]
    [Route("api/[controller]")]
    public class MissingExtraEntryController : Controller
    {
        private readonly IMissingExtraEntryService _missingExtraEntryService;
        public MissingExtraEntryController(IMissingExtraEntryService missingExtraEntryService)
        {
            _missingExtraEntryService = missingExtraEntryService;
        }

        [HttpPost("Entry")]
        public async Task<IActionResult> MissingExtraEntry([FromBody] MissingExtraEntryModel Data)
        {
            var Result = await _missingExtraEntryService.MissingExtraEntry(Data);
            if (!Result)
                return Problem();
            return Created();
        }


        [HttpGet("List")]
        public async Task<IActionResult> MissingAndExtraEntryList(string OCBID)
        {
            var Data = await _missingExtraEntryService.MissingExtraItemHistory(OCBID);
            if (Data?.Count > 0)
                return Ok(Data);
            else
                return NoContent();
        }
    }
}
