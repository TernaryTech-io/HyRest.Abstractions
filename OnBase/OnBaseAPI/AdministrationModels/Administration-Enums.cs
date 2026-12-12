using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HyRest;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SecurityKeywordBaseModelSecurityKeywordOperator
{

    [System.Runtime.Serialization.EnumMember(Value = @"Equal")]
    Equal = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"NotEqual")]
    NotEqual = 1,

}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SecurityKeywordBaseModelSecurityKeywordType
{

    [System.Runtime.Serialization.EnumMember(Value = @"Retrieval")]
    Retrieval = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"Indexing")]
    Indexing = 1,

}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum GeneralSettingsApplicationConfiguration
{

    [System.Runtime.Serialization.EnumMember(Value = @"None")]
    None = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"AnyApplicationType")]
    AnyApplicationType = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"OnlyTypesWithUserGroupSecurity")]
    OnlyTypesWithUserGroupSecurity = 2,

}


[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UsersUserGroupsUserConfiguration
{

    [System.Runtime.Serialization.EnumMember(Value = @"None")]
    None = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"User Account Admin")]
    [JsonStringEnumMemberName("User Account Admin")]
    User_Account_Admin = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"User Update Admin")]
    [JsonStringEnumMemberName("User Update Admin")]
    User_Update_Admin = 2,

    [System.Runtime.Serialization.EnumMember(Value = @"Password Admin")]
    [JsonStringEnumMemberName("Password Admin")]
    Password_Admin = 3,

}


[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProductsWorkflowConfiguration
{

    [System.Runtime.Serialization.EnumMember(Value = @"None")]
    None = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"All Life Cycles")]
    [JsonStringEnumMemberName("All Life Cycles")]
    All_Life_Cycles = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"Assigned Life Cycles")]
    [JsonStringEnumMemberName("Assigned Life Cycles")]
    Assigned_Life_Cycles = 2,

}


[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ConfigurationRightsApplicationConfiguration
{

    [System.Runtime.Serialization.EnumMember(Value = @"None")]
    None = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"AnyApplicationType")]
    AnyApplicationType = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"OnlyTypesWithUserGroupSecurity")]
    OnlyTypesWithUserGroupSecurity = 2,

}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PatchCommandOp
{

    [System.Runtime.Serialization.EnumMember(Value = @"add")]
    [JsonStringEnumMemberName("add")]
    Add = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"remove")]
    [JsonStringEnumMemberName("remove")]
    Remove = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"replace")]
    [JsonStringEnumMemberName("replace")]
    Replace = 2,

    [System.Runtime.Serialization.EnumMember(Value = @"move")]
    [JsonStringEnumMemberName("move")]
    Move = 3,

    [System.Runtime.Serialization.EnumMember(Value = @"copy")]
    [JsonStringEnumMemberName("copy")]
    Copy = 4,

    [System.Runtime.Serialization.EnumMember(Value = @"test")]
    [JsonStringEnumMemberName("test")]
    Test = 5,

}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ChangeType
{

    [System.Runtime.Serialization.EnumMember(Value = @"Create")]
    Create = 0,

    [System.Runtime.Serialization.EnumMember(Value = @"Update")]
    Update = 1,

    [System.Runtime.Serialization.EnumMember(Value = @"Delete")]
    Delete = 2,

}