namespace HOSP_OSS_WASM.DTO
{
    public class QTicketsDTO
    {
        public long sub_det_id { get; set; }
        public int totalPending { get; set; }
        public int totalCount { get; set; }
        public string transtype { get; set; }
        public int printque { get; set; }
        public string waitingtime { get; set; }
        public string dateprinted { get; set; }
        public string status { get; set; }


    }
}
