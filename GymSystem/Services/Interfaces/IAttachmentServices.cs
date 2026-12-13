namespace GymSystem.Services.Interfaces
{
    public interface IAttachmentServices
    {
        public Task<string?> UploadFile(Stream FileStream, string filename, string FolderName, CancellationToken ct = default);
        public Task<bool> Delete(string filename, string FolderName);
        public (Stream FileStream , string ContentType) ? GetFile(string filename, string FolderName);
    
    }
}
