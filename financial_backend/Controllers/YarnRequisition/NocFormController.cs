using garmentsiq.Dto;
using garmentsiq.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace garmentsiq.Controllers
{
    [Route("api/v1/nocform")]
    [ApiController]
    public class NocFormController : ControllerBase
    {
        private readonly NocFormService _nocformservice;
        private readonly ILogger<NocFormController> _logger;

        public NocFormController(NocFormService nocformservice, ILogger<NocFormController> logger)
        {
            _nocformservice = nocformservice;
            _logger = logger;
        }

        [HttpGet("section-one/subcategory")]
        public async Task<IActionResult> GetSubCategory([FromQuery] int? stlid = null)
        {
            var data = await _nocformservice.GetSubCategoryListAsync(stlid);
            return Ok(data);
        }


        [HttpGet("partsnameandwastage")]
        public async Task<IActionResult> Getpartsnameandwastage()
        {
            var data = await _nocformservice.GetPartsAndProcessWastageAsync();
            return Ok(data);
        }

        [HttpGet("section-three/sizewisepcs")]
        public async Task<IActionResult> GetSizewisepcs([FromQuery] int? stlid = null)
        {
            var data = await _nocformservice.GetSizeWisePcsAsync(stlid);
            return Ok(data);
        }




        [HttpGet("getnoc/{nocId}")]
        public async Task<IActionResult> GetNocById(int nocId)
        {
            _logger.LogInformation("Getting NOC form data for nocId: {nocId}", nocId);
            var result = await _nocformservice.GetNocByIdAsync(nocId);
            return Ok(result);
        }


    


        [HttpPost("saveNocForm")]
        public async Task<IActionResult> SaveNocForm([FromBody] JsonElement payload)
        {
            try
            {
                _logger.LogInformation("Saving NOC form data for StlCod: {payload}", payload);

                int styleId = payload.GetProperty("StlCod").GetInt32();
                int colorId = payload.GetProperty("ColorCod").GetInt32();
                int createdBy = payload.GetProperty("Createdby").GetInt32();
                int buyerid = payload.GetProperty("buyerid").GetInt32();
                var sizeWisePcs = payload.GetProperty("sizes");
                var noclbs = payload.GetProperty("subcatnoc");
                var partsList = payload.GetProperty("parts");
                var processWastage = payload.GetProperty("processWastage");


                await _nocformservice.SaveNocFormDataAsync(styleId, colorId, sizeWisePcs, partsList, processWastage, buyerid, createdBy, noclbs);
                return Ok(new { success = true, message = "Data saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving NOC form data");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



        [HttpPost("updateNocForm/{nocId}")]
        public async Task<IActionResult> UpdateNocForm(int nocId, [FromBody] JsonElement payload)
        {
            try
            {
                _logger.LogInformation("Updating NOC form data for NocId: {nocId}", nocId);

                int styleId = payload.GetProperty("StlCod").GetInt32();
                int colorId = payload.GetProperty("ColorCod").GetInt32();
                int createdBy = payload.GetProperty("Createdby").GetInt32();
                int buyerid = payload.GetProperty("buyerid").GetInt32();

                var sizeWisePcs = payload.GetProperty("sizes");
                var noclbs = payload.GetProperty("subcatnoc");
                var partsList = payload.GetProperty("parts");
                var processWastage = payload.GetProperty("processWastage");

                await _nocformservice.UpdateNocFormDataAsync(

                    styleId,
                    colorId,
                    sizeWisePcs,
                    partsList,
                    processWastage,
                    buyerid,
                    createdBy,
                    noclbs,
                      nocId
                );

                return Ok(new { success = true, message = "Data updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating NOC form data");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }







        [HttpPost("nocapproval")]
        public async Task<IActionResult> UpdateNocForm([FromBody] JsonElement payload)
        {
            try
            {
                int createdby = payload.GetProperty("createdby").GetInt32();

                int userid = payload.GetProperty("userid").GetInt32();
                var approvalType = payload.GetProperty("approvalType").GetString();

                await _nocformservice.UpdateApprovalSystem(createdby, userid, approvalType);

                return Ok(new { success = true, message = "Data updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating NOC form data");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }




          [HttpPost("nocapprovalchange")]
        public async Task<IActionResult> NocApprovalChange([FromBody] JsonElement payload)
        {
            try
            {
                _logger.LogInformation("Updating NOC form data for payload: {payload}", payload);
                int createdby = payload.GetProperty("createdby").GetInt32();
                int nocid = payload.GetProperty("nocid").GetInt32();
                var approvalType = payload.GetProperty("approvalType").GetString();
                var usertype = payload.GetProperty("usertype").GetString();

              var message =  await _nocformservice.NocApprovalChangeAsync(createdby, approvalType,nocid,usertype);

                return Ok(new { success = true, message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating NOC form data");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }




    }
}
