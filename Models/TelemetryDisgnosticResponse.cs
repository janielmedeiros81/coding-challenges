namespace TelemetryApi.Models 
{
    public class TelemetryDiagnosticResponse 
    {
        public TelemetryData? LatestTelemetry {get; set;}
        public string Status {get; set;} = string.Empty;
    }
}