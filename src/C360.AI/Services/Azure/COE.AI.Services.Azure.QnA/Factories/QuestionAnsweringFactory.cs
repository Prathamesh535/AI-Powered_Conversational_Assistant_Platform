using Azure;
using Azure.AI.Language.QuestionAnswering;
using COE.AI.Infra.Contracts.FAQ.Factories;
using COE.AI.Services.Azure.FAQ.Models;
using System;
using System.Collections.Generic;

namespace COE.AI.Services.Azure.FAQ.Factories
{
    public class QuestionAnsweringFactory : IQuestionAnsweringFactory
    {
        protected KnowledgeBaseConfig KnowledgeBaseConfig { get; private set; }

        private static Dictionary<string, QuestionAnsweringProject> _projects;

        private static Dictionary<string, QuestionAnsweringClient> _clients;

        public QuestionAnsweringFactory(KnowledgeBaseConfig knowledgeBaseConfig)
        {
            this.KnowledgeBaseConfig = knowledgeBaseConfig;

            if (_projects == null)
            {
                _projects = new Dictionary<string, QuestionAnsweringProject>();

                foreach (var key in knowledgeBaseConfig.ConnectionConfig.Keys)
                {
                    var config = knowledgeBaseConfig.ConnectionConfig[key];
                    _projects.Add(key, new QuestionAnsweringProject(config.ProjectName, config.Deployment));
                }
            }

            if (_clients == null)
            {
                _clients = new Dictionary<string, QuestionAnsweringClient>();

                foreach (var key in knowledgeBaseConfig.ConnectionConfig.Keys)
                {
                    var config = knowledgeBaseConfig.ConnectionConfig[key];
                    _clients.Add(key, new QuestionAnsweringClient(new Uri(config.EndpointHostname), new AzureKeyCredential(config.AuthKey)));
                }
            }
        }

        public QuestionAnsweringClient GetQuestionAnsweringClient(string localeCode)
        {
            return _clients[localeCode];
        }

        public QuestionAnsweringProject GetQuestionAnsweringProject(string localeCode)
        {
            return _projects[localeCode];
        }
    }
}
