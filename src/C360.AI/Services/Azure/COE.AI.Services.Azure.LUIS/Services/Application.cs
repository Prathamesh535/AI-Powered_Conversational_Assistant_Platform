// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace COE.AI.Services.Azure.LanguageService.Services
{
    /// <summary>
    /// Data describing a Language Understanding Service application.
    /// </summary>
    public class Application
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Application"/> class.
        /// </summary>
        /// <param name="projectName">Language Understanding Service project name.</param>
        /// <param name="deploymentName">Language Understanding Service model deployment name.</param>
        /// <param name="endpointKey">Language Understanding Service subscription or endpoint key.</param>
        /// <param name="endpoint">Language Understanding Service endpoint to use like https://mytextanalyticsresource.cognitive.azure.com.</param>
        public Application(string projectName, string deploymentName, string endpointKey, string endpoint)
            : this((projectName, deploymentName, endpointKey, endpoint))
        {
        }

        private Application(ValueTuple<string, string, string, string> props)
        {
            var (projectName, deploymentName, endpointKey, endpoint) = props;

            if (string.IsNullOrWhiteSpace(projectName))
            {
                throw new ArgumentNullException("projectName value is Null or whitespace. Please use a valid projectName.");
            }

            if (string.IsNullOrWhiteSpace(deploymentName))
            {
                throw new ArgumentNullException("deploymentName value is Null or whitespace. Please use a valid deploymentName.");
            }

            if (string.IsNullOrWhiteSpace(endpointKey))
            {
                throw new ArgumentNullException("endpointKey value is Null or whitespace. Please use a valid endpointKey.");
            }

            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new ArgumentNullException("Endpoint value is Null or whitespace. Please use a valid endpoint.");
            }

            if (!Guid.TryParse(endpointKey, out var _))
            {
                throw new ArgumentException($"\"{endpointKey}\" is not a valid Language Understanding Service subscription key.");
            }

            if (!Uri.IsWellFormedUriString(endpoint, UriKind.Absolute))
            {
                throw new ArgumentException($"\"{endpoint}\" is not a valid Language Understanding Service endpoint.");
            }

            ProjectName = projectName;
            DeploymentName = deploymentName;
            EndpointKey = endpointKey;
            Endpoint = endpoint;
        }

        /// <summary>
        /// Gets or sets the Language Understanding Service project name.
        /// </summary>
        /// <value>
        /// Language Understanding Service project name.
        /// </value>
        public string ProjectName { get; set; }

        /// <summary>
        /// Gets or sets Language Understanding Service model deployment name.
        /// </summary>
        /// <value>
        /// Language Understanding Service model deployment name.
        /// </value>
        public string DeploymentName { get; set; }

        /// <summary>
        /// Gets or sets Language Understanding Service subscription or endpoint key.
        /// </summary>
        /// <value>
        /// Language Understanding Service subscription or endpoint key.
        /// </value>
        public string EndpointKey { get; set; }

        /// <summary>
        /// Gets or sets Language Understanding Service endpoint like https://mytextanalyticsresource.cognitive.azure.com.
        /// </summary>
        /// <value>
        /// Language Understanding Service endpoint where application is hosted.
        /// </value>
        public string Endpoint { get; set; }
    }
}
