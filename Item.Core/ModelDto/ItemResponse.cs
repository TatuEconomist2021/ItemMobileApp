using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Item.Core.ModelDto
{
    public class ItemResponse
    {
        public int TotalCount { get; set; }
        public List<ItemDto> Items { get; set; } = new();
    }
}
