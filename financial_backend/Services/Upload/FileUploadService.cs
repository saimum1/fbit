// public class FileUploadService
// {
//     private readonly IWebHostEnvironment _env;

//     public FileUploadService(IWebHostEnvironment env)
//     {
//         _env = env;
//     }

// public async Task<string> UploadAsync(IFormFile file)
// {
//     if (file == null || file.Length == 0)
//         throw new Exception("File is empty");

//     var uploadRoot = Path.Combine(_env.ContentRootPath, "Uploads");

//     if (!Directory.Exists(uploadRoot))
//         Directory.CreateDirectory(uploadRoot);

//     var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
//     var fullPath = Path.Combine(uploadRoot, fileName);

//     using var stream = new FileStream(fullPath, FileMode.Create);
//     await file.CopyToAsync(stream);

//     // ✅ RETURN ONLY FILE NAME
//     return fileName;
// }

// }






using garmentsiq.DapperConnection;
using DocumentFormat.OpenXml.Drawing.Charts;



namespace garmentsiq.IdentityServices;
public class FileUploadService
{
    private readonly DapperService _dapper;

    public FileUploadService(DapperService dapper)
    {
        _dapper = dapper;
    }

    // Upload a file to SQL Server
    public async Task<string> UploadAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("File is empty");

        var fileId = Guid.NewGuid();
        var fileName = $"{fileId}{Path.GetExtension(file.FileName)}";

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var fileData = ms.ToArray();

        string sql = @"
            INSERT INTO UserFiles (FileId, FileName, ContentType, FileData)
            VALUES (@FileId, @FileName, @ContentType, @FileData)";

        await _dapper.ExecuteAsync(
            sql,
            Data.DatabaseConnectionName.Maintenance,
            new
            {
                FileId = fileId,
                FileName = fileName,
                ContentType = file.ContentType,
                FileData = fileData
            });

        // ✅ Return only the file name for frontend
        return fileName;
    }

    // Download file by fileName
    public async Task<(byte[] data, string contentType)?> DownloadAsync(string fileName)
    {
        string sql = @"
            SELECT FileData, ContentType 
            FROM UserFiles 
            WHERE FileName = @FileName";

        var file = await _dapper.QueryFirstOrDefaultAsync<(byte[] FileData, string ContentType)?>(
            sql,
            Data.DatabaseConnectionName.Maintenance,
            new { FileName = fileName }
        );

        if (file.HasValue)
            return (file.Value.FileData, file.Value.ContentType);

        return null;
    }
}
