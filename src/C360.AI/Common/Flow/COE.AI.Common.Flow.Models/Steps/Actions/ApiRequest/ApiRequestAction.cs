namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest
{
    public class ApiRequestAction : StepAction, IStepAction<ApiRequestActionConfiguration>
    {
        public ApiRequestAction() : base(StepActionType.HttpRequest)
        {
            this.Configuration = new ApiRequestActionConfiguration();
        }

        public ApiRequestActionConfiguration Configuration { get; set; }

        public override void Reset()
        {
            this.Configuration.Request.Params.Clear();
            this.Configuration.Request.Headers.Clear();
            this.Configuration.Request.Url = string.Empty;
            this.Configuration.Request.Body = null;
            this.Result = null;
            this.Status = StepActionStatus.NotStarted;
        }
    }
}
