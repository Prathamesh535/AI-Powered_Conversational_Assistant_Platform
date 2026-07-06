using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload.Contracts
{
    public interface ILocalFileManager
    {
        Task<string?> DownloadAndGetFileLocalPath(string url, string fileName);

        void DeleteFile(string path);
    }
}
