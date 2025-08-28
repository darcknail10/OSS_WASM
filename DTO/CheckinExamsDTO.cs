namespace HOSP_OSS_WASM.DTO
{
    public class CheckinExamsDTO
    {
        public long checkid { get; set; }
        public long sub_det_id { get; set; }
        public string exam_code { get; set; }
        public string product_name { get; set; }
        public string? iswalkin { get; set; }
        public string? QueDept { get; set; }
        public string? request_no { get; set; }
        public string? exam_no { get; set; }
        public string? que_stat { get; set; }
        public string? fullname { get; set; }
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
        public long? timeslotid { get; set; }
        //Add-on
        public bool isSelectedexam { get; set; }
        public string? isOnQueue { get; set; }
        public DateTime? queue_datetime { get; set; }

        public string? css_style { get; set; }
        public string? tableheadername { get; set; }
        public string? lastdatetime { get; set; }

    }
}
