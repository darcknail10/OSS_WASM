using HOSP_OSS_WASM.DTO;

namespace HOSP_OSS_WASM.Services
{
    public interface IQueService
    {
        Task<List<ProductsDTO>> getChargesInHIS(string oss_id, string account_no);
        Task<CheckinDTO> getCheckinDetails(string oss_id);
        Task<CheckinListDTO> getCheckinExamsPerDept(string oss_id, DateTime dtselect);
        Task<List<TicketDTO>> GetQueDetails(string location);
        Task<List<TicketDTO>> GetQueDetailsPerDepartment(string dept);
        Task<CheckinDTO> QCallCheckinExams(CheckinDTO chkdto);
        Task<CheckinDTO> QCheckinExams(CheckinListDTO checkinlistdto);
        Task<List<TimeslotsSchedDTO>> QGetScheduledExam(string dept, DateTime dtselect);
        Task<TimeslotsSchedDTO> QManageTimeslot(TimeslotsSchedDTO tslotdto);
        Task<TicketDTO> UpdateQueDetails(TicketDTO ticket);
    }
}
