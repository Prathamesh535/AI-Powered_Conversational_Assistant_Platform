using COE.AI.Flow.Steps.FileUpload.Contracts;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload
{
    public class LocalFileManager : ILocalFileManager
    {
        public async Task<string?> DownloadAndGetFileLocalPath(string url, string fileName)
        {
            var localFilePath = Path.Combine(Path.GetTempPath(), fileName);

            HttpClient client = new HttpClient();
            using HttpResponseMessage response = await client.GetAsync(url);
            using HttpContent content = response.Content;
            if (response.StatusCode != HttpStatusCode.OK)
            {
                return null;
            }

            var streamContent = await content.ReadAsStreamAsync();

            using (var fs = new FileStream(localFilePath, FileMode.CreateNew))
            {
                await response.Content.CopyToAsync(fs);
            }

            return localFilePath;
        }

        public void DeleteFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
