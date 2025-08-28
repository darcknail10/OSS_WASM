using HOSP_OSS_WASM.DTO;

namespace HOSP_OSS_WASM.Services
{
    public class QueService : IQueService
    {
        private readonly IAPIServices _apiService;

        public QueService(IAPIServices apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<TicketDTO>> GetQueDetails(string location)
        {
            try
            {
                var resp = await _apiService.InvokeGetAsync<List<TicketDTO>>("api/Queue/QGeneratePerDepartment/" + location);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<TicketDTO>> GetQueDetailsPerDepartment(string dept)
        {
            try
            {
                var resp = await _apiService.InvokeGetAsync<List<TicketDTO>>("api/Queue/QGeneratePerSignalR/" + dept);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TicketDTO> UpdateQueDetails(TicketDTO ticket)
        {
            try
            {
                //var resp = await _apiService.InvokeGetAsync<List<Que_Details>>("api/QueDetails/QueUpdate/" + dept);
                var resp = await _apiService.InvokeRetPostAsync<TicketDTO, TicketDTO>("api/Queue/QUpdateCall", ticket);

                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<ProductsDTO>> getChargesInHIS(string oss_id,string account_no)
        {
            try
            {
                var resp = await _apiService.InvokeGetAsync<List<ProductsDTO>>("api/HIS/QHISCharges/" + oss_id + "/" + account_no);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CheckinDTO> getCheckinDetails(string oss_id)
        {
            try
            {
                var resp = await _apiService.InvokeGetAsync<CheckinDTO>("api/HIS/QCheckInDetails/" + oss_id);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CheckinDTO> QCheckinExams(CheckinListDTO checkinlistdto)
        {
            try
            {
                var resp = await _apiService.InvokeRetPostAsync<CheckinDTO, CheckinListDTO>("api/Queue/QCheckinExams", checkinlistdto);

                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CheckinListDTO> getCheckinExamsPerDept(string dept, DateTime dtselect)
        {
            try
            {
                var strdtselect = dtselect.ToString("yyyy-MM-dd");
                var resp = await _apiService.InvokeGetAsync<CheckinListDTO>("api/Queue/QCheckinExamsPerDept/" + dept + "/" + strdtselect);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CheckinDTO> QCallCheckinExams(CheckinDTO chkdto)
        {
            try
            {
                var resp = await _apiService.InvokeRetPostAsync<CheckinDTO, CheckinDTO>("api/Queue/QCallCheckinExams", chkdto);

                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TimeslotsSchedDTO> QManageTimeslot(TimeslotsSchedDTO tslotdto)
        {
            try
            {
                var resp = await _apiService.InvokeRetPostAsync<TimeslotsSchedDTO, TimeslotsSchedDTO>("api/Queue/QManageTimeslot", tslotdto);

                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<TimeslotsSchedDTO>> QGetScheduledExam(string dept, DateTime dtselect)
        {
            try
            {
                var strdtselect = dtselect.ToString("yyyy-MM-dd");
                var resp = await _apiService.InvokeGetAsync<List<TimeslotsSchedDTO>>("api/Queue/QGetScheduledExam/" + dept + "/" + strdtselect);
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
