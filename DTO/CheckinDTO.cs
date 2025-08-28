namespace HOSP_OSS_WASM.DTO
{
    public class CheckinDTO
    {
        public bool ShowDetails { get; set; }
        public bool isSelectedexam { get; set; }
        public long sub_det_id { get; set; }
        public long sub_id { get; set; }
        public long oss_id { get; set; }
        public string location { get; set; }
        public string QueDept { get; set; }
        public string? req_stat { get; set; }
        public string? isSMS { get; set; }
        public string? fullname { get; set; }
        public string transtype { get; set; }
        public int printque_num { get; set; }
        public string user_created { get; set; }
        public DateTime date_created { get; set; }
        public string? called_user { get; set; }
        public DateTime? called_datetime { get; set; }
        public string? served_user { get; set; }
        public DateTime? served_date { get; set; }
        public string? done_user { get; set; }
        public DateTime? done_date { get; set; }
        public string? cancelled_user { get; set; }
        public DateTime? cancelled_date { get; set; }
        public string? waitingtime { get; set; }
        public string? css_style { get; set; }
        public string? stat_fulldesc { get; set; }
        public string? counter { get; set; }
        public List<CheckinExamsDTO> listcheckinexams { get; set; }

    }
}
