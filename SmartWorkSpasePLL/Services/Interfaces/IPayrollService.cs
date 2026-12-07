
using SmartWorkSpasePLL.Dtos.Respons;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IPayrollService
    {
        Task<List<PayrollResponse>> GeneratePayrollsAsync(
            int year,
            int month);

        Task<List<PayrollResponse>> GetAllPayrollsAsync(
            int? year = null,
            int? month = null);

        Task<List<PayrollResponse>> GetMyPayrollsAsync(
            string employeeId);

        Task<PayrollResponse> GetPayrollByIdAsync(
            int id,
            string currentUserId,
            bool canViewAll);

        Task<PayrollResponse> SubmitForApprovalAsync(int id);

        Task<PayrollResponse> ApprovePayrollAsync(
            int id,
            string approverId);

        Task<PayrollResponse> MarkPayrollAsPaidAsync(int id);

        Task<PayrollSummaryResponse> GetPayrollSummaryAsync(
            int year,
            int month);
    }
}
