namespace COE.AI.Flow.Models
{
    public enum ComparisonType
    {
        IsNotNull,
        IsNull,
        IsTrue,
        IsFalse,
        IsEqualTo,
        IsNotEqualTo,
        IsGreaterThan,
        IsLessThan,
        IsGreaterThanOrEqual,
        IsLessThanOrEqual,
        IsCollectionEmpty,
        IsCollectionNotEmpty,
        IsCollectionCountGreaterThan,
        IsCollectionCountLessThan,
    }

    public enum FieldType
    {
        Simple,
        SimpleArray,
        ObjectArray,
        ObjectArrayIndex,
    }

    // TODO: Rename this to Data Type
    public enum FieldValueType
    {
        Integer,
        Fraction,
        Boolean,
        String,
        DateTime,
        Object,
        Array,
        Enum,
    }

    public enum StepType
    {
        Unknown,
        PreInitiationStep, // TODO: All the pre-initiation steps should be at the start and one after other.
        InitiationStep,
        SequentialStep,
        ConditionalStep,
        ConfirmationStep,
        // There can be only one of the below step type per workflow. It is triggered when the
        // user input doesn't match anything or the next step in the workflow cannot be resolved.
        UnknownInputStep,
        InterruptConfirmationStep,
        TerminationStep,
        TerminationConfirmation,
        PendingClaimConfirmationStep,
        LogoutNotificationStep,
    }

    public enum StepExecutionStatus
    {
        Unknown,
        NotStarted,
        WaitingOnUserInput,
        Completed,
        Skipped,
        Interrupted,
        Aborted,
        ActionFailed,
        InProgress, // This flag could be useful for long-running background processes that are part of the workflow.
        Cancelled,   // This is not used now but could be useful when we have an admin panel showing
                    // the steps that are in execution and the users have the ability to cancel them.
    }

    public enum StepResultType
    {
        Unknown,
        None,
        Text,
        Email,
        Number,
        Boolean,
        ButtonSelect,
        DateTime,
        FileUpload,
        MultiFileUpload,
        LocationSelect,
        Object,
        HeroCard,
        AdaptiveCard,
        Login,
        Termination,
        TextValidation,
        Interruption,
    }

    public enum ConditionEvaluationType
    {
        AllMustSatisfy,
        AnyOneCanSatisfy,
    }

    public enum StepActionType
    {
        Default,
        FileUpload,
        HttpRequest,
        TemplateGeneration,
    }

    public enum StepActionStatus
    {
        Unknown,
        NotStarted,
        Executing,
        CompletedSuccessfully,
        CompletedUnsuccessfully,
        Aborted,
        Cancelled,
    }

    public enum ConversationFlowTriggerType
    {
        None,
        Intent,
    }

    public enum DataSourceType
    {
        Unknown,
        InitialData,
        StepInput, // The current step's input
        StepActionResult,
        StepExecutionStatus,
        StepActionStatus,
        ConversationData,
        PreviousStepInput,
        PreviousStepData,
        PreviousStepExecutionStatus,
        PreviousStepActionResult,
        PreviousStepActionStatus,
        LastExecutedStepInput,
        LastExecutedStepExecutionStatus,
        LastExecutedStepActionResult,
        LastExecutedStepActionStatus,
        Intent,
        Constant, // A hard-coded value given the source definition
        Guid, // A random GUID
        GuidHex, // A random GUID without the hyphens
        CurrentUtcDateTime, // The current date and time in UTC.
    }

    public enum DataSourceDataType
    {
        Value,
        Collection,
    }

    /// <summary>
    /// This enum specifies where to put the value defined by the source.
    /// A step should be able to set data in conversation data or the data of itself ONLY.
    /// </summary>
    public enum DataTargetType
    {
        Unknown,
        StepData,
        StepResultValue,
        StepReply,
        ConversationData,
        NextStepResult,
        NextStepRely,
    }

    public enum DataMapType
    {
        ValueToValue, // Map a given target value to a source value.
        ExpressionToValue, // Evaluate an arithmetic or a boolean source expression to get the required target value.
        CollectionToCollection, // Create a target collection using a source collection.
        CollectionValuesToButtonControls, // Create a list of button controls using a collection as a source.
        ValueFromCollectionCount, // The count of a source collection.
        CollectionPopulationFromValueAsCount, // Use the value as the source to populate the source with so many entries.
        CollectionToValue, // Get the source collection and set that as the value of a target object.
        FillValueInCollection, // Repeatedly fill the same simple value in the target collection. No usecase as of now.
    }

    public enum ArrayValueCountSourceType
    {
        Default,
        Predefined,
        StepInput,
        // The below sources are not used as of now.
        ConversationData,
        ActionResult,
    }

    public enum DataTransformOperationType
    {
        None,
        StringToInteger,
        StringToBoolean,
        StringToFraction,
        StringToDateTime,
        DateTimeToString,
        IntegerToString,
        FractionToString,
        BooleanToString,
        StringReplace,
        StringSplit,
        StringJoin,
        StringToLowerCase,
        StringToUpperCase,
        StringToSnakeCase,
        StringToCamelCase,
        EnumerateSourceCollection,
    }
}
