using COE.AI.Flow.Steps.FileUpload.Contracts;
using COE.AI.Flow.Steps.FileUpload.Contracts.Uploaders;
using COE.AI.Flow.Steps.FileUpload.Uploaders;
using Microsoft.Extensions.DependencyInjection;

namespace COE.AI.Flow.Steps.FileUpload.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddFileUploadAction(this IServiceCollection services)
        {
            services.AddScoped<IFileUploadActionExecutor, FileUploadActionExecutor>();
            services.AddScoped<IFileUploadEntityMapper, FileUploadEntityMapper>();
            services.AddScoped<IBlobStorageUploader, BlobStorageUploader>();
            services.AddScoped<IMFilesUploader, MFilesUploader>();
            services.AddScoped<ILocalFileManager, LocalFileManager>();

            return services;
        }
    }
}
