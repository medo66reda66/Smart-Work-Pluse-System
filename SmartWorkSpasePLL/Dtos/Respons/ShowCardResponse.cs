using SmartWorkSpaseADL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class ShowCardResponse
    {
        public int Id { get; set; }
        public string userName { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; }
    }
}
