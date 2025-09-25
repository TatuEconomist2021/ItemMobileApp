using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Item.Core.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ItemSortField
    {
        [EnumMember(Value = "ItemId")]
        ItemId,

        [EnumMember(Value = "ItemName")]
        ItemName,

        [EnumMember(Value = "ItemType")]
        ItemType,

        [EnumMember(Value = "ItemDate")]
        ItemDate,
    }

}
