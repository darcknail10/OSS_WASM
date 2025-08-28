namespace HOSP_OSS_WASM.DTO
{
    public class TicketDTO
    {
        public string? account_no { get; set; }
        public long? sub_det_id { get; set; }
        public string? status { get; set; }
        public long sub_id { get; set; }
        public string qmain_user_created { get; set; }
        public DateTime qmain_date_created { get; set; }
        public long oss_id { get; set; }
        public string trans_type { get; set; }
        public int printque_num { get; set; }
        public string qsub_user_created { get; set; }
        public DateTime qsub_date_created { get; set; }
        public string location { get; set; }
        public string department { get; set; }
        public DateTime schedule_date { get; set; }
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
        public string? qdept { get; set; }
        public string? isSMS { get; set; }
        public DateTime? sms_date { get; set; }
        public string? counter { get; set; }
        public string? ticket_iden { get; set; }
    }
}
