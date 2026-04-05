using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class PaginationParams
    {

        private const int MaxPageSize = 500;
        public int PageIndex { get; set; } = 1;
        private int _pageSize = 50;


        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
        public string Sort { get; set; }
         

    }
}
