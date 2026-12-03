using SmartWorkSpaseADL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class ShowAttendanceRecordResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsLeaveDay { get; set; }          // اليوم ده اتحسب من الـ 3 أيام إجازة
        public bool? IsDeleted { get; set; }

        public List<ShowCardResponse>? Cards { get; set; }  // List of cards associated with the attendance record
    }
}
