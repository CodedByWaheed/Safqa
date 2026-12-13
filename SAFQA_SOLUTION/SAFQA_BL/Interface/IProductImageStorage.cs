namespace SAFQA_BL.Interface;

public interface IProductImageStorage
{
    Task<string> UploadAsync(Stream stream,string fileName,string contentType,CancellationToken cancellationToken);

    Task DeleteAsync(string imageUrl, CancellationToken cancellationToken);
}