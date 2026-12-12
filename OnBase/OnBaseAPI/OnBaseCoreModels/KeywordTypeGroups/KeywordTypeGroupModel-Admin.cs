using System.Collections.ObjectModel;
using System.Text.Json.Serialization;


namespace HyRest.API.Models;

/// <summary>
/// Keyword Type Group data.
/// </summary>

public partial class KeywordTypeGroupModel : OnBaseItemType
{
    /// <summary>
    /// This keyset allows mutliple keysets to be selected when therer are duplicate rows for the same primary.
    /// </summary>
    [JsonPropertyName("multiInstanceKeywordTypeGroup")]
    public bool MultiInstanceKeywordTypeGroup { get; set; }

    /// <summary>
    /// This keygroup stores NULL values in the table.
    /// </summary>
    [JsonPropertyName("nullAllowed")]
    public bool NullAllowed { get; set; }

    /// <summary>
    /// The document date is stored in the keygroup table.
    /// </summary>
    [JsonPropertyName("dateStored")]
    public bool DateStored { get; set; }
}


public partial class KeywordTypeGroupPOST : KeywordTypeGroupModel
{
    /// <summary>Not sent: on a new group, <see cref="KeywordTypeAssignments"/> carries the <c>keywordTypes</c> property.</summary>
    [JsonIgnore]
    public new ICollection<KeywordTypeModel> KeywordTypes
    {
        get => base.KeywordTypes;
        set => base.KeywordTypes = value;
    }

    /// <summary>
    /// An array of keyword types and squence numbers on keyword type groups.
    /// </summary>
    [JsonPropertyName("keywordTypes")]
    [System.ComponentModel.DataAnnotations.Required]
    public ICollection<KeywordTypeKeywordTypeGroupAssignment> KeywordTypeAssignments { get; set; } = new Collection<KeywordTypeKeywordTypeGroupAssignment>();

}