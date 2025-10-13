using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Attributes;

namespace WebServiceBackend.Core.Dtos.Requests
{
    public class AddUserRequest
    {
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
