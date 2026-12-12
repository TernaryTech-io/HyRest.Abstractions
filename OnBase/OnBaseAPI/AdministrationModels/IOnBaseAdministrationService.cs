namespace HyRest.OnBase.ApiServices;

/// <summary>
/// Calls the OnBase Administration REST API. Each method returns <see langword="null"/> (or <see langword="false"/>)
/// when OnBase answers 404, and throws for any other failure.
/// </summary>
/// <remarks>
/// <para>Most code uses the <see cref="Administration.IOnBaseAdministration"/> object model instead of this service.</para>
/// <para>List methods return identifiers (an id and a name) and read every page; get one item by id for its full
/// configuration. Nothing is cached: administration reads always reach the server, so they see changes made
/// elsewhere.</para>
/// <para>Methods that replace an item take an optional <c>contentHash</c>: the <c>X-Custom-Content-Hash</c> header
/// OnBase returned when the item was read (see <see cref="ContentHash"/>). Sending it back lets OnBase refuse the
/// update when the item changed in the meantime.</para>
/// </remarks>
public interface IOnBaseAdministrationService : IOnBaseService
{
    /// <summary>The number of items requested per page by the list methods.</summary>
    const int PageSize = 1000;

    /// <summary>The name of the header that carries an item's content hash.</summary>
    const string ContentHashHeader = "X-Custom-Content-Hash";

    /// <summary>The content hash OnBase returned with <paramref name="model"/>, or <see langword="null"/> if it sent none.</summary>
    static string? ContentHash(HylandBase? model)
    {
        if (model is null)
            return null;
        foreach (var (key, value) in model.AdditionalProperties)
        {
            if (!string.Equals(key, ContentHashHeader, StringComparison.OrdinalIgnoreCase))
                continue;
            return value switch
            {
                IEnumerable<string> values => values.FirstOrDefault(),
                _ => value?.ToString()
            };
        }
        return null;
    }

    // ---- Health ----

    /// <summary>Checks that the Administration API is reachable and healthy.</summary>
    /// <returns><see langword="true"/> when it answered successfully.</returns>
    Task<bool> HealthCheck(CancellationToken token = default);

    // ---- Users ----

    /// <summary>The users the current user can see, every page.</summary>
    /// <param name="serviceAccount">Only service accounts (<see langword="true"/>), only other users (<see langword="false"/>), or both.</param>
    /// <param name="token">Cancels the request.</param>
    Task<UserCollectionModel?> GetUsers(bool? serviceAccount = null, CancellationToken token = default);

    /// <summary>The users with the given ids.</summary>
    Task<UserCollectionModel?> GetUsersByIds(IEnumerable<string> ids, CancellationToken token = default);

    /// <summary>One user, by id or by name.</summary>
    Task<UserModel?> GetUser(string identifier, CancellationToken token = default);

    /// <summary>Creates a user.</summary>
    Task<UserModel?> CreateUser(UserPOSTModel user, CancellationToken token = default);

    /// <summary>Replaces a user's settings.</summary>
    Task<UserModel?> UpdateUser(string userId, UserModel user, string? contentHash = null, CancellationToken token = default);

    /// <summary>Sets a user's password.</summary>
    Task<bool> ChangePassword(string userId, UserPasswordModel password, CancellationToken token = default);

    /// <summary>The current user's administration permissions.</summary>
    Task<UserPermissions?> GetMyPermissions(CancellationToken token = default);

    /// <summary>The security keywords assigned directly to a user.</summary>
    Task<UserSecurityKeywordCollection?> GetUserSecurityKeywords(string userId, CancellationToken token = default);

    /// <summary>User group memberships, for one user, one user group, or both.</summary>
    Task<UserGroupUserAssignmentCollectionModel?> GetUserGroupMemberships(string? userGroupId = null, string? userId = null, CancellationToken token = default);

    /// <summary>
    /// Replaces user group memberships. With <paramref name="userId"/>, sets that user's groups; with
    /// <paramref name="userGroupId"/>, sets that group's members.
    /// </summary>
    Task<UserGroupUserAssignmentCollectionModel?> SetUserGroupMemberships(IEnumerable<UserGroupUserAssignmentModel> assignments, string? userGroupId = null, string? userId = null, CancellationToken token = default);

    // ---- User groups ----

    /// <summary>The user groups the current user can see, every page.</summary>
    Task<UserGroupCollectionModel?> GetUserGroups(CancellationToken token = default);

    /// <summary>One user group, by id or by name.</summary>
    Task<UserGroupModel?> GetUserGroup(string identifier, CancellationToken token = default);

    /// <summary>Creates a user group.</summary>
    Task<UserGroupModel?> CreateUserGroup(UserGroupPOST userGroup, CancellationToken token = default);

    /// <summary>Replaces a user group's settings.</summary>
    Task<UserGroupModel?> UpdateUserGroup(string userGroupId, UserGroupModel userGroup, string? contentHash = null, CancellationToken token = default);

    /// <summary>A user group's privileges.</summary>
    Task<UserGroupPrivilegesModel?> GetPrivileges(string userGroupId, CancellationToken token = default);

    /// <summary>Replaces a user group's privileges.</summary>
    Task<UserGroupPrivilegesModel?> UpdatePrivileges(string userGroupId, UserGroupPrivilegesModel privileges, string? contentHash = null, CancellationToken token = default);

    /// <summary>A user group's configuration rights.</summary>
    Task<UserGroupConfigurationRightsModel?> GetConfigurationRights(string userGroupId, CancellationToken token = default);

    /// <summary>Replaces a user group's configuration rights.</summary>
    Task<UserGroupConfigurationRightsModel?> UpdateConfigurationRights(string userGroupId, UserGroupConfigurationRightsModel rights, string? contentHash = null, CancellationToken token = default);

    /// <summary>A user group's product rights.</summary>
    Task<UserGroupProductRightsModel?> GetProductRights(string userGroupId, CancellationToken token = default);

    /// <summary>Replaces a user group's product rights.</summary>
    Task<UserGroupProductRightsModel?> UpdateProductRights(string userGroupId, UserGroupProductRightsModel rights, string? contentHash = null, CancellationToken token = default);

    /// <summary>The security keywords assigned to a user group.</summary>
    Task<UserGroupSecurityKeywordCollection?> GetUserGroupSecurityKeywords(string userGroupId, CancellationToken token = default);

    /// <summary>Which user groups can use which document types, for one group, one document type, or both.</summary>
    Task<UserGroupDocumentTypeAssignmentCollection?> GetDocumentTypeRights(string? userGroupId = null, string? documentTypeId = null, CancellationToken token = default);

    /// <summary>
    /// Replaces document type rights. With <paramref name="userGroupId"/>, sets the document types that group can use;
    /// with <paramref name="documentTypeId"/>, sets the groups that can use that document type.
    /// </summary>
    Task<UserGroupDocumentTypeAssignmentCollection?> SetDocumentTypeRights(IEnumerable<UserGroupDocumentTypeAssignment> assignments, string? userGroupId = null, string? documentTypeId = null, CancellationToken token = default);

    /// <summary>Which user groups can use which document type groups, for one user group, one document type group, or both.</summary>
    Task<UserGroupDocumentTypeGroupAssignmentCollection?> GetDocumentTypeGroupRights(string? userGroupId = null, string? documentTypeGroupId = null, CancellationToken token = default);

    /// <summary>Replaces the user groups that can use a document type group.</summary>
    Task<UserGroupDocumentTypeGroupAssignmentCollection?> SetDocumentTypeGroupRights(string documentTypeGroupId, IEnumerable<UserGroupDocumentTypeGroupAssignment> assignments, CancellationToken token = default);

    // ---- Password policies ----

    /// <summary>The password policies, every page.</summary>
    Task<PasswordPolicyCollectionModel?> GetPasswordPolicies(CancellationToken token = default);

    /// <summary>One password policy, by id.</summary>
    Task<PasswordPolicyModel?> GetPasswordPolicy(string passwordPolicyId, CancellationToken token = default);

    /// <summary>Creates a password policy.</summary>
    Task<PasswordPolicyModel?> CreatePasswordPolicy(PasswordPolicyModel policy, CancellationToken token = default);

    /// <summary>Replaces a password policy.</summary>
    Task<PasswordPolicyModel?> UpdatePasswordPolicy(string passwordPolicyId, PasswordPolicyModel policy, string? contentHash = null, CancellationToken token = default);

    /// <summary>Updates the sequence numbers and descriptions of several password policies at once.</summary>
    Task<PasswordPolicyCollectionModel?> UpdatePasswordPolicies(PasswordPolicyCollectionModel policies, CancellationToken token = default);

    /// <summary>Makes a password policy the system default.</summary>
    /// <param name="passwordPolicyId">The policy's id: OnBase identifies it by its number.</param>
    /// <param name="token">Cancels the request.</param>
    Task<bool> SetDefaultPasswordPolicy(int passwordPolicyId, CancellationToken token = default);

    // ---- Document types ----

    /// <summary>The document types, every page.</summary>
    Task<DocumentTypeCollectionModel?> GetDocumentTypes(CancellationToken token = default);

    /// <summary>One document type's configuration, by id.</summary>
    Task<DocumentTypeModel?> GetDocumentType(string documentTypeId, CancellationToken token = default);

    /// <summary>Creates a document type.</summary>
    Task<DocumentTypeModel?> CreateDocumentType(DocumentTypePOST documentType, CancellationToken token = default);

    /// <summary>Replaces a document type's configuration.</summary>
    Task<DocumentTypeModel?> UpdateDocumentType(string documentTypeId, DocumentTypeModel documentType, string? contentHash = null, CancellationToken token = default);

    /// <summary>Changes part of a document type's configuration with JSON Patch commands.</summary>
    Task<DocumentTypeModel?> PatchDocumentType(string documentTypeId, IEnumerable<PatchCommand> commands, CancellationToken token = default);

    /// <summary>The keyword types (and keyword type groups) on a document type.</summary>
    Task<DocumentTypeKeywordTypeAssignmentCollection?> GetDocumentTypeKeywordTypes(string documentTypeId, CancellationToken token = default);

    /// <summary>Replaces the keyword types (and keyword type groups) on a document type.</summary>
    Task<DocumentTypeKeywordTypeAssignmentCollection?> SetDocumentTypeKeywordTypes(string documentTypeId, IEnumerable<DocumentTypeKeywordTypeAssignment> assignments, CancellationToken token = default);

    /// <summary>Keyword type assignments, for one keyword type, one document type, or both.</summary>
    Task<DocumentTypeKeywordTypeAssignmentCollection?> GetKeywordTypeAssignments(string? keywordTypeId = null, string? documentTypeId = null, CancellationToken token = default);

    /// <summary>Keyword type group assignments, for one keyword type group, one document type, or both.</summary>
    Task<DocumentTypeKeywordTypeGroupAssignmentCollection?> GetKeywordTypeGroupAssignments(string? keywordTypeGroupId = null, string? documentTypeId = null, CancellationToken token = default);

    // ---- Document type groups ----

    /// <summary>The document type groups, every page.</summary>
    Task<DocumentTypeGroupCollectionModel?> GetDocumentTypeGroups(CancellationToken token = default);

    /// <summary>One document type group's configuration, by id.</summary>
    Task<DocumentTypeGroupModel?> GetDocumentTypeGroup(string documentTypeGroupId, CancellationToken token = default);

    /// <summary>Creates a document type group.</summary>
    Task<DocumentTypeGroupModel?> CreateDocumentTypeGroup(DocumentTypeGroupPOST documentTypeGroup, CancellationToken token = default);

    /// <summary>Replaces a document type group's configuration.</summary>
    Task<DocumentTypeGroupModel?> UpdateDocumentTypeGroup(string documentTypeGroupId, DocumentTypeGroupModel documentTypeGroup, string? contentHash = null, CancellationToken token = default);

    /// <summary>Changes part of a document type group's configuration with JSON Patch commands.</summary>
    Task<DocumentTypeGroupModel?> PatchDocumentTypeGroup(string documentTypeGroupId, IEnumerable<PatchCommand> commands, CancellationToken token = default);

    // ---- Keyword types ----

    /// <summary>The keyword types, every page.</summary>
    Task<KeywordTypeCollectionModel?> GetKeywordTypes(CancellationToken token = default);

    /// <summary>One keyword type's configuration, by id.</summary>
    Task<KeywordTypeModel?> GetKeywordType(string keywordTypeId, CancellationToken token = default);

    /// <summary>Creates a keyword type.</summary>
    Task<KeywordTypeModel?> CreateKeywordType(KeywordTypeModel keywordType, CancellationToken token = default);

    /// <summary>Replaces a keyword type's configuration.</summary>
    Task<KeywordTypeModel?> UpdateKeywordType(string keywordTypeId, KeywordTypeModel keywordType, string? contentHash = null, CancellationToken token = default);

    /// <summary>Changes part of a keyword type's configuration with JSON Patch commands.</summary>
    Task<KeywordTypeModel?> PatchKeywordType(string keywordTypeId, IEnumerable<PatchCommand> commands, CancellationToken token = default);

    /// <summary>A keyword type's dataset: the values offered for it.</summary>
    Task<KeywordDatasetCollectionModel?> GetDataset(string keywordTypeId, CancellationToken token = default);

    /// <summary>Replaces a keyword type's dataset.</summary>
    Task<KeywordDatasetCollectionModel?> SetDataset(string keywordTypeId, IEnumerable<KeywordDatasetValueModel> values, CancellationToken token = default);

    // ---- Keyword type groups ----

    /// <summary>The keyword type groups, every page.</summary>
    Task<KeywordTypeGroupCollectionModel?> GetKeywordTypeGroups(CancellationToken token = default);

    /// <summary>One keyword type group's configuration, by id.</summary>
    Task<KeywordTypeGroupModel?> GetKeywordTypeGroup(string keywordTypeGroupId, CancellationToken token = default);

    /// <summary>Creates a keyword type group.</summary>
    Task<KeywordTypeGroupModel?> CreateKeywordTypeGroup(KeywordTypeGroupPOST keywordTypeGroup, CancellationToken token = default);

    /// <summary>Replaces a keyword type group's configuration.</summary>
    Task<KeywordTypeGroupModel?> UpdateKeywordTypeGroup(string keywordTypeGroupId, KeywordTypeGroupModel keywordTypeGroup, string? contentHash = null, CancellationToken token = default);

    /// <summary>The keyword types in keyword type groups, for one group, one keyword type, or both.</summary>
    Task<KeywordTypeKeywordTypeGroupsCollectionRetrieval?> GetKeywordTypeGroupMembers(string? keywordTypeGroupId = null, string? keywordTypeId = null, CancellationToken token = default);

    /// <summary>Adds or resequences the keyword types in a keyword type group.</summary>
    Task<KeywordTypeKeywordTypeGroupCollectionAssignment?> SetKeywordTypeGroupMembers(string keywordTypeGroupId, IEnumerable<KeywordTypeKeywordTypeGroupAssignment> members, CancellationToken token = default);

    // ---- File types ----

    /// <summary>The file types, every page.</summary>
    Task<FileTypeCollectionModel?> GetFileTypes(CancellationToken token = default);

    /// <summary>One file type's configuration, by id.</summary>
    Task<FileTypeModel?> GetFileType(string fileTypeId, CancellationToken token = default);

    /// <summary>Creates a file type.</summary>
    Task<FileTypeModel?> CreateFileType(FileTypeModel fileType, CancellationToken token = default);

    /// <summary>Replaces a file type's configuration.</summary>
    Task<FileTypeModel?> UpdateFileType(string fileTypeId, FileTypeModel fileType, string? contentHash = null, CancellationToken token = default);

    /// <summary>Changes part of a file type's configuration with JSON Patch commands.</summary>
    Task<FileTypeModel?> PatchFileType(string fileTypeId, IEnumerable<PatchCommand> commands, CancellationToken token = default);

    /// <summary>Deletes a file type.</summary>
    Task<bool> DeleteFileType(string fileTypeId, CancellationToken token = default);

    /// <summary>The display types a file type can use.</summary>
    Task<DisplayTypeWithValuesCollectionModel?> GetDisplayTypes(CancellationToken token = default);

    // ---- Disk groups ----

    /// <summary>The disk groups, optionally filtered by type or id.</summary>
    Task<DiskGroupCollectionModel?> GetDiskGroups(IEnumerable<string>? types = null, IEnumerable<string>? ids = null, CancellationToken token = default);

    // ---- Change events ----

    /// <summary>Searches the configuration change log. Every filter is optional.</summary>
    /// <param name="before">Only changes before this time, in the format <c>yyyy-MM-dd HH:mm:ss.fff</c>.</param>
    /// <param name="after">Only changes after this time, in the same format.</param>
    /// <param name="authorId">Only changes made by this user id.</param>
    /// <param name="itemType">Only changes to this item type number.</param>
    /// <param name="itemName">Only changes to items with this name.</param>
    /// <param name="itemId">Only changes to the item with this id.</param>
    /// <param name="changeType">Only creates, updates or deletes.</param>
    /// <param name="token">Cancels the request.</param>
    Task<ChangeEventCollection?> GetChangeEvents(string? before = null, string? after = null, string? authorId = null, string? itemType = null,
        string? itemName = null, string? itemId = null, ChangeType? changeType = null, CancellationToken token = default);

    /// <summary>The values a change event's change type can take.</summary>
    Task<PropertyDescription?> GetChangeTypes(CancellationToken token = default);

    /// <summary>The values a change event's change source can take.</summary>
    Task<PropertyDescription?> GetChangeSources(CancellationToken token = default);

    /// <summary>The values a change event's item type can take.</summary>
    Task<PropertyDescription?> GetChangeItemTypes(CancellationToken token = default);

    // ---- System ----

    /// <summary>The system settings the API exposes.</summary>
    Task<SystemSettingCollectionModel?> GetSystemSettings(CancellationToken token = default);

    /// <summary>Changes system settings with JSON Patch commands.</summary>
    Task<SystemSettingModel?> PatchSystemSettings(IEnumerable<PatchCommand> commands, CancellationToken token = default);

    /// <summary>Information about the OnBase installation.</summary>
    Task<SystemInformationModel?> GetSystemInformation(CancellationToken token = default);

    // ---- Environment Value Management (EVM) ----

    /// <summary>The configuration types EVM can set values for.</summary>
    Task<IReadOnlyList<EvConfigType>?> GetEvConfigTypes(CancellationToken token = default);

    /// <summary>The source values of one configuration type.</summary>
    Task<IReadOnlyList<SourceValue>?> GetSourceValues(string configurationTypeId, CancellationToken token = default);

    /// <summary>The EVM value sets.</summary>
    Task<ValueSetCollectionModel?> GetValueSets(CancellationToken token = default);

    /// <summary>Creates a value set.</summary>
    Task<ValueSetModel?> CreateValueSet(ValueSetModel valueSet, CancellationToken token = default);

    /// <summary>Replaces a value set.</summary>
    Task<ValueSetModel?> UpdateValueSet(string valueSetId, ValueSetModel valueSet, CancellationToken token = default);

    /// <summary>Deletes a value set.</summary>
    Task<bool> DeleteValueSet(string valueSetId, CancellationToken token = default);

    /// <summary>The destination values in a value set.</summary>
    Task<DestinationValueCollectionModel?> GetDestinationValues(string valueSetId, CancellationToken token = default);

    /// <summary>Creates a destination value.</summary>
    Task<DestinationValueModel?> CreateDestinationValue(DestinationValueModel value, CancellationToken token = default);

    /// <summary>Replaces a destination value.</summary>
    Task<DestinationValueModel?> UpdateDestinationValue(string destinationValueId, DestinationValueModel value, CancellationToken token = default);

    /// <summary>Deletes a destination value.</summary>
    Task<bool> DeleteDestinationValue(string destinationValueId, CancellationToken token = default);

    // ---- Insight Discovery ----

    /// <summary>The Insight Discovery connection settings.</summary>
    Task<InsightDiscoverySysteminformationModel?> GetInsightSystemInfo(CancellationToken token = default);

    /// <summary>Creates the Insight Discovery connection settings.</summary>
    Task<InsightDiscoverySysteminformationModel?> CreateInsightSystemInfo(InsightDiscoverySysteminformationModel info, CancellationToken token = default);

    /// <summary>Replaces the Insight Discovery connection settings.</summary>
    Task<InsightDiscoverySysteminformationModel?> UpdateInsightSystemInfo(InsightDiscoverySysteminformationModel info, string? contentHash = null, CancellationToken token = default);

    /// <summary>The Insight collections.</summary>
    Task<InsightDiscoveryCollectionCollection?> GetInsightCollections(CancellationToken token = default);

    /// <summary>One Insight collection.</summary>
    Task<InsightDiscoveryCollection?> GetInsightCollection(string insightCollectionId, CancellationToken token = default);

    /// <summary>Creates an Insight collection.</summary>
    Task<InsightDiscoveryCollection?> CreateInsightCollection(InsightDiscoveryCollection collection, CancellationToken token = default);

    /// <summary>Replaces an Insight collection.</summary>
    Task<InsightDiscoveryCollection?> UpdateInsightCollection(string insightCollectionId, InsightDiscoveryCollection collection, string? contentHash = null, CancellationToken token = default);

    /// <summary>The document types sent to Insight collections.</summary>
    Task<InsightCollectionDocumentTypeAssignmentCollection?> GetInsightDocumentTypes(string? insightCollectionId = null, string? documentTypeId = null, CancellationToken token = default);

    /// <summary>Replaces the document types sent to Insight collections.</summary>
    Task<InsightCollectionDocumentTypeAssignmentCollection?> SetInsightDocumentTypes(IEnumerable<InsightCollectionDocumentTypeAssignment> assignments, string? insightCollectionId = null, string? documentTypeId = null, CancellationToken token = default);

    /// <summary>The keyword types sent to Insight collections.</summary>
    Task<InsightCollectionKeywordTypeAssignmentCollection?> GetInsightKeywordTypes(string? insightCollectionId = null, string? documentTypeId = null, string? keywordTypeId = null, CancellationToken token = default);

    /// <summary>Replaces the keyword types sent to Insight collections.</summary>
    Task<InsightCollectionKeywordTypeAssignmentCollection?> SetInsightKeywordTypes(IEnumerable<InsightCollectionKeywordTypeAssignment> assignments, string? insightCollectionId = null, string? documentTypeId = null, string? keywordTypeId = null, CancellationToken token = default);

    /// <summary>The file types sent to Insight collections.</summary>
    Task<InsightCollectionFileTypesAssignmentCollection?> GetInsightFileTypes(string? insightCollectionId = null, string? documentTypeId = null, string? fileTypeId = null, CancellationToken token = default);

    /// <summary>Replaces the file types sent to Insight collections.</summary>
    Task<InsightCollectionFileTypesAssignmentCollection?> SetInsightFileTypes(IEnumerable<InsightCollectionFileTypesAssignment> assignments, string? insightCollectionId = null, string? documentTypeId = null, string? fileTypeId = null, CancellationToken token = default);
}
