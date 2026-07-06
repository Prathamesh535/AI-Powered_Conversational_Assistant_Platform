// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.
using COE.AI.Services.Azure.LanguageService.Services;

namespace COE.AI.Services.Azure.LanguageService.Models
{
    /// <summary>
    /// Options for interacting with the Language Understanding Service. 
    /// </summary>
    public class Options
    {
        /// <summary>
        /// Creates an instance of  <see cref="Options"/> containing the Language Understanding Service Application as well as optional configurations.
        /// </summary>
        public Options(Application app)
        {
            Application = app;
        }

        /// <summary>
        /// An instance of the <see cref="Application"/> class containing connection details for your Language Understanding Service application.
        /// </summary>
        public Application Application { get; }

        /// <summary>
        /// If true, the query will be kept by the service for customers to further review, to improve the model quality.
        /// </summary>
        public bool? IsLoggingEnabled { get; set; }

        /// <summary>
        /// The language to be used with this recognizer.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// If set to true, the service will return a more verbose response.
        /// </summary>
        public bool? Verbose { get; set; }

        /// <summary>
        /// The name of the target project this request is sending to directly.
        /// </summary>
        public string DirectTarget { get; set; }
    }
}
