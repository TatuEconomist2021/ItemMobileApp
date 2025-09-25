using Item.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Item.Core.ModelDto
{
    public class ItemQueryParameters
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public ItemSortField SortBy { get; set; } = ItemSortField.ItemDate;
        public bool SortAsc { get; set; } = false;
    }

}
