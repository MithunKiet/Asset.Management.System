using AMS.Model.Pagging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Filter
{
    public class FilterModel
    {
        public string FilterType { get; set; }
        public string Type { get; set; }
        public string Filter { get; set; }
    }

    public class SortModel
    {
        public string ColId { get; set; } // Column to sort by
        public string Sort { get; set; }  // "asc" or "desc"
    }

    public class GridRequest: PaginationParams
    {
        public Dictionary<string, FilterModel> FilterModel { get; set; }
        public List<SortModel> SortModel { get; set; }
    }
}
