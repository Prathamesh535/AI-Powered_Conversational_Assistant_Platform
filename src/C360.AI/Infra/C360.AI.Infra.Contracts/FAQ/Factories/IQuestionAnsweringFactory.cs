using Azure.AI.Language.QuestionAnswering;

namespace COE.AI.Infra.Contracts.FAQ.Factories
{
    public interface IQuestionAnsweringFactory
    {
        public QuestionAnsweringProject GetQuestionAnsweringProject(string regionCode);

        public QuestionAnsweringClient GetQuestionAnsweringClient(string regionCode);
    }
}
