namespace HyRest.OnBase.ApiServices;

/// <summary>
/// Calls the OnBase Workflow REST API. Each method returns <see langword="null"/> (or <see langword="false"/>)
/// when OnBase answers 404, and throws for any other failure.
/// </summary>
/// <remarks>Most code uses the <see cref="Workflow.IOnBaseWorkflow"/> object model instead of this service.</remarks>
public interface IOnBaseWorkflowService : IOnBaseService
{
    /// <summary>The life cycles the user can see.</summary>
    Task<LifeCycleCollectionModel?> GetLifeCycles(CancellationToken token = default);

    /// <summary>One life cycle.</summary>
    Task<LifeCycleModel?> GetLifeCycle(string lifeCycleId, CancellationToken token = default);

    /// <summary>The queues the user can see, optionally only those of one life cycle.</summary>
    Task<QueueCollectionModel?> GetQueues(string? lifeCycleId = null, CancellationToken token = default);

    /// <summary>One queue.</summary>
    Task<QueueModel?> GetQueue(string queueId, CancellationToken token = default);

    /// <summary>The inbox filters of a queue.</summary>
    Task<WorkflowFilterCollectionModel?> GetQueueFilters(string queueId, CancellationToken token = default);

    /// <summary>Runs a work item query against a queue.</summary>
    Task<QueueQueryResultModel?> GetQueueWorkItems(string queueId, QueueWorkItemQueryModel query, CancellationToken token = default);

    /// <summary>The ad hoc tasks available in a queue.</summary>
    Task<AdHocTaskCollectionModel?> GetAdHocTasks(string queueId, CancellationToken token = default);

    /// <summary>One ad hoc task.</summary>
    Task<AdHocTaskModel?> GetAdHocTask(string adHocTaskId, CancellationToken token = default);

    /// <summary>Runs an ad hoc task on work items in a queue.</summary>
    Task<ExecuteTaskResultModel?> ExecuteAdHocTask(string adHocTaskId, string queueId, ExecuteTaskModel request, CancellationToken token = default);

    /// <summary>The system tasks, optionally only those for one kind of work item or item type.</summary>
    Task<SystemTaskCollectionModel?> GetSystemTasks(WorkItemTypeEnum? workItemType = null, string? itemTypeId = null, CancellationToken token = default);

    /// <summary>One system task.</summary>
    Task<SystemTaskModel?> GetSystemTask(string systemTaskId, CancellationToken token = default);

    /// <summary>Runs a system task on work items.</summary>
    Task<ExecuteTaskResultModel?> ExecuteSystemTask(string systemTaskId, ExecuteTaskModel request, CancellationToken token = default);

    /// <summary>Cancels a task execution that is waiting for user interaction.</summary>
    /// <returns><see langword="false"/> if OnBase no longer knows the operation.</returns>
    Task<bool> CancelTask(string operationId, CancellationToken token = default);

    /// <summary>Answers a task execution that is waiting for user interaction, and lets it continue.</summary>
    Task<ExecuteTaskResultModel?> ResumeTask(string operationId, ExecuteTaskUIResponseBreakpointModel response, CancellationToken token = default);

    /// <summary>Where a work item is: the life cycles and queues it is in.</summary>
    Task<WorkItemLocationCollectionModel?> GetWorkItemLocations(WorkItemTypeEnum workItemType, string id, string? classId = null, CancellationToken token = default);

    /// <summary>A work item's Workflow history, optionally narrowed by life cycle, queue and dates.</summary>
    Task<WorkItemWorkFlowHistoryModel?> GetWorkItemHistory(WorkItemTypeEnum workItemType, string id, string? classId = null, string? lifeCycleId = null,
        string? queueId = null, DateTimeOffset? startDate = null, DateTimeOffset? endDate = null, CancellationToken token = default);

    /// <summary>Workflow actions, optionally only those of one life cycle.</summary>
    Task<ActionCollectionModel?> GetActions(int? lifeCycleId = null, CancellationToken token = default);

    /// <summary>One Workflow action.</summary>
    Task<ActionModel?> GetAction(string actionId, CancellationToken token = default);

    /// <summary>Workflow rules, optionally only those of one life cycle.</summary>
    Task<RuleCollectionModel?> GetRules(int? lifeCycleId = null, CancellationToken token = default);

    /// <summary>One Workflow rule.</summary>
    Task<RuleModel?> GetRule(string ruleId, CancellationToken token = default);

    /// <summary>Workflow task lists, optionally only those of one life cycle.</summary>
    Task<TaskListCollectionModel?> GetTaskLists(int? lifeCycleId = null, CancellationToken token = default);

    /// <summary>One Workflow task list.</summary>
    Task<TaskListModel?> GetTaskList(string taskListId, CancellationToken token = default);

    /// <summary>The API tasks.</summary>
    Task<ApiTaskCollectionModel?> GetApiTasks(CancellationToken token = default);

    /// <summary>One API task.</summary>
    Task<ApiTaskModel?> GetApiTask(string apiTaskId, CancellationToken token = default);

    /// <summary>Runs an API task.</summary>
    Task<ExecuteTaskResultModel?> ExecuteApiTask(string apiTaskId, ExecuteApiTaskModel request, CancellationToken token = default);

    /// <summary>The Workflow Approval Management approval roles.</summary>
    Task<ApprovalRoleCollectionModel?> GetApprovalRoles(CancellationToken token = default);

    /// <summary>One approval role.</summary>
    Task<ApprovalRoleModel?> GetApprovalRole(string approvalRoleId, CancellationToken token = default);

    /// <summary>Checks that the Workflow API is up and reports its versions.</summary>
    Task<Response?> HealthCheck(CancellationToken token = default);
}
