using SmartWorkSpaseADL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class UserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }

        public string Email { get; set; } = string.Empty;
        public decimal BasicSalary { get; set; }
        public string Department { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Gavernate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string gender { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public string managerName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
