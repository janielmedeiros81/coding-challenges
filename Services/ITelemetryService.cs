using TelemetryApi.Models;

namespace TelemetryApi.Services
{
    public interface ITelemetryService
    {
        void AddTelemetry(TelemetryData telemetry);
        TelemetryDiagnosticResponse GetDiagnostic(string clientId);
    }
}