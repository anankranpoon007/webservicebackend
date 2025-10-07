using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServiceBackend.Core.Dtos.Responses
{
    public class PaginationResponse
    {
        public int TotalItems { get; set; }
        public int PageSize { get; set; } = 0;
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
