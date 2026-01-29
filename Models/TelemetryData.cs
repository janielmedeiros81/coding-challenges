namespace TelemetryApi.Models
{
    public class TelemetryData
    {
        public string ClientId {get; set;} =string.Empty;
        public DateTime Timestamp {get; set;}
        public float CpuUsage {get; set;}
        public float MemoryUsage {get; set;}
        public int DiskErrors {get; set;}
        public int NetworkLatency {get; set;}
    }
}