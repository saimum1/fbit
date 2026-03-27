// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;

// [ApiController]
// [Route("api/v1/fileupload")]
// public class FileUploadController : ControllerBase
// {
//     private readonly IWebHostEnvironment _env;

//     private readonly FileUploadService _fileUploadService;

//     public FileUploadController(FileUploadService fileUploadService, IWebHostEnvironment env)
//     {
//         _fileUploadService = fileUploadService;
//         _env = env;
//     }

// [HttpPost("upload")]
// public async Task<IActionResult> Upload([FromForm] IFormFile file)
// {
//     var fileName = await _fileUploadService.UploadAsync(file);

//     return Ok(new
//     {
//         success = true,
//         fileName // 👈 store this
//     });
// }



// [HttpGet("download/{fileName}")]
// public IActionResult Download(string fileName)
// {
//     var fullPath = Path.Combine(
//         _env.ContentRootPath,
//         "Uploads",
//         fileName
//     );

//     if (!System.IO.File.Exists(fullPath))
//         return NotFound();

//     return PhysicalFile(fullPath, "application/octet-stream");
// }



// }



using garmentsiq.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/v1/fileupload")]
public class FileUploadController : ControllerBase
{
    private readonly FileUploadService _fileUploadService;

    public FileUploadController(FileUploadService fileUploadService)
    {
        _fileUploadService = fileUploadService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] IFormFile file)
    {
        var fileName = await _fileUploadService.UploadAsync(file);

        return Ok(new
        {
            success = true,
            fileName // frontend will continue to use this
        });
    }

    [HttpGet("download/{fileName}")]
    public async Task<IActionResult> Download(string fileName)
    {
        var file = await _fileUploadService.DownloadAsync(fileName);

        if (file == null)
            return NotFound();

        return File(file.Value.data, file.Value.contentType, fileName);
    }
}
