using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServiceBackend.Core.Dtos.Responses
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = null!;
        public string? Password { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string Fullname { get; set; } = string.Empty;

        public string GroupCode { get; set; } = string.Empty!;
        public string RoleCode { get; set; } = string.Empty!;

        public string IsActive { get; set; } = "Y";
        public string? CreateBy { get; set; }
    }
}
