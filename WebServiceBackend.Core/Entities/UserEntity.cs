using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Attributes;

namespace WebServiceBackend.Core.Entities
{
    [Table("MstUser")]
    public class UserEntity
    {
        public Guid Id { get; set; }
        [Encrypted]
        [PersonalData]
        public string Username { get; set; } = null!;
        [Encrypted]
        public string? Password { get; set; } = null!;
        [Encrypted]
        [PersonalData]
        public string Email { get; set; } = null!;
        [Encrypted]
        [PersonalData]
        public string? Phone { get; set; }
        [Encrypted]
        [PersonalData]
        public string Fullname { get; set; } = string.Empty;

        public string GroupCode { get; set; } = string.Empty!;
        public string RoleCode { get; set; } = string.Empty!;

        [Encrypted]
        public string? LastAccessToken { get; set; } = null!;
        public DateTime? LastRefreshTokenExpires { get; set; }

        [Required]
        [MaxLength(1)]
        public string IsActive { get; set; } = "Y";
        
        [MaxLength(255)]
        public string? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        [MaxLength(255)]
        public string? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        [MaxLength(255)]
        public string? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }


    }
}
