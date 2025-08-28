namespace HOSP_OSS_WASM.DTO
{
    public class TimeslotsSchedDTO
    {
        public long timeslotid { get; set; }
        public DateTime dt_start { get; set; }
        public DateTime dt_end { get; set; }
        public string? fullname { get; set; }
        public string transtype { get; set; }
        public int printque_num { get; set; }
        public long? oss_id { get; set; }
        public long? sub_id { get; set; }
        public string sched_user_created { get; set; }
        public DateTime sched_date_created { get; set; }
        public string location { get; set; }
        public string? QueDept { get; set; }
        public string? exam_code { get; set; }
        public string? request_no { get; set; }
        public string? exam_no { get; set; }
        public string? user_created { get; set; }
        public DateTime? date_created { get; set; }
        public string? called_user { get; set; }
        public DateTime? called_datetime { get; set; }
        public string? served_user { get; set; }
        public DateTime? served_date { get; set; }
        public string? done_user { get; set; }
        public DateTime? done_date { get; set; }
        public string? cancelled_user { get; set; }
        public DateTime? cancelled_date { get; set; }
        public string? que_stat { get; set; }
        public string? remarks { get; set; }
        public string? css_style { get; set; }
        public string? stat_fulldesc { get; set; }
        public string? counter { get; set; }
    }
}
