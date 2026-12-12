using HyRest.OnBase.ApiServices;

namespace HyRest.OnBase.WorkView;

/// <summary>Calls the OnBase WorkView REST API.</summary>
/// <remarks>
/// Every method returns <see langword="null"/> (or <see langword="false"/>) when OnBase answers 404:
/// the item does not exist or the user cannot see it. Object changes that OnBase rejects throw
/// <see cref="WorkViewValidationException"/>; any other failure throws.
/// </remarks>
public interface IOnBaseWorkViewService : IOnBaseService
{
    /// <summary>Gets the applications the user can see.</summary>
    Task<ApplicationCollectionModel?> GetApplications(CancellationToken token = default);

    /// <summary>Gets one application.</summary>
    Task<ApplicationModel?> GetApplication(string applicationId, CancellationToken token = default);

    /// <summary>Gets an application's classes.</summary>
    Task<ClassCollectionModel?> GetClasses(string applicationId, CancellationToken token = default);

    /// <summary>Gets the classes of an application that objects can be created in directly.</summary>
    Task<ClassCollectionModel?> GetDirectCreationClasses(string applicationId, CancellationToken token = default);

    /// <summary>Gets one class.</summary>
    Task<ClassModel?> GetClass(string classId, CancellationToken token = default);

    /// <summary>Gets what the user may do with objects of a class.</summary>
    Task<ClassAccessRights?> GetAccessRights(string classId, CancellationToken token = default);

    /// <summary>Gets a class's attributes.</summary>
    Task<AttributeCollectionModel?> GetAttributes(string classId, CancellationToken token = default);

    /// <summary>Gets one attribute of a class.</summary>
    Task<AttributeModel?> GetAttribute(string attributeId, string classId, CancellationToken token = default);

    /// <summary>Gets a class's filters, without their details.</summary>
    Task<FilterCollectionModel?> GetFilters(string classId, CancellationToken token = default);

    /// <summary>Gets a filter's columns, constraints and sort order.</summary>
    Task<FilterModel?> GetFilter(string filterId, CancellationToken token = default);

    /// <summary>Gets an application's filter bars.</summary>
    Task<FilterBarCollectionModel?> GetFilterBars(string applicationId, CancellationToken token = default);

    /// <summary>Gets the items of a filter bar.</summary>
    Task<FilterBarItemCollectionModel?> GetFilterBarItems(string filterBarId, CancellationToken token = default);

    /// <summary>Gets a data set's configuration.</summary>
    Task<DataSetModel?> GetDataSet(string dataSetId, CancellationToken token = default);

    /// <summary>Gets the values of a data set, optionally the ones under a parent data set's value.</summary>
    Task<DataSetValueCollectionModel?> GetDataSetValues(string dataSetId, string? parentValue = null, CancellationToken token = default);

    /// <summary>Gets the values of a filter-backed data set: creates the query and reads its results.</summary>
    Task<DataSetValueCollectionModel?> QueryDataSet(string dataSetId, FilterDataSetModelV2 query, CancellationToken token = default);

    /// <summary>Gets the values of the data set behind one of a filter's entry constraints.</summary>
    Task<DataSetValueCollectionModel?> QueryFilterDataSet(string filterId, string dataSetId, FilterDataSetModel query, CancellationToken token = default);

    /// <summary>Gets an object's local attribute values.</summary>
    Task<ObjectResultModel?> GetObject(string key, CancellationToken token = default);

    /// <summary>Creates an object in a class and returns its key.</summary>
    Task<ObjectResultKeyModel?> CreateObject(string classId, ObjectCreateModel model, CancellationToken token = default);

    /// <summary>Sets attribute values on an object. Returns <see langword="false"/> if the object does not exist.</summary>
    Task<bool> UpdateObject(string key, ObjectUpdateModel model, CancellationToken token = default);

    /// <summary>Marks an object as deleted. Returns <see langword="false"/> if the object does not exist.</summary>
    Task<bool> DeleteObject(string key, CancellationToken token = default);

    /// <summary>Reads attribute values of an object, including values through relations (dotted data addresses).</summary>
    Task<ObjectResultModel?> GetViewData(string key, ObjectQueryModel query, CancellationToken token = default);

    /// <summary>Runs a query without a saved filter: creates the query and reads its results.</summary>
    Task<FilterResultCollectionModel?> QueryObjects(DynamicFilterModelV2 query, CancellationToken token = default);

    /// <summary>Runs a saved filter: creates the query and reads its results.</summary>
    Task<FilterResultCollectionModel?> ExecuteFilter(ExecuteFilterSettingsModelV2 query, CancellationToken token = default);

    /// <summary>Reads a setting the user saved for an application, filter or other item.</summary>
    Task<SettingModel?> GetUserSetting(ObjectType objectType, string objectKey, string settingType, CancellationToken token = default);

    /// <summary>Saves a setting for the user on an application, filter or other item.</summary>
    Task<bool> SetUserSetting(ObjectType objectType, string objectKey, string settingType, string? value, CancellationToken token = default);
}
