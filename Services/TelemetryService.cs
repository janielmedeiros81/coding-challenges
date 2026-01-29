using TelemetryApi.Models;
using TelemetryApi.Repositories;

namespace TelemetryApi.Services
{
    public class TelemetryService: ITelemetryService 
    {
        private readonly ITelemetryRepository _repository;

        public TelemetryService(ITelemetryRepository repository) 
        {
            _repository = repository;
        }

        public void AddTelemetry(TelemetryData telemetry)
        {
            if (telemetry.CpuUssage < 0 || telemetry.CpuUssage > 100)
                throw new ArgumentOutOfRangeException(nameof(telemetry.CpuUssage));
            
            if (telemetry.MemoryUsage < 0 || telemetry.MemoryUsage > 100)
                throw new ArgumentOutOfRangeException(nameof(telemetry.MemoryUsage));
            
            if (telemetry.DiskErrors < 0)
                throw new ArgumentOutOfRangeException(nameof(telemetry.DiskErrors));
            
            if (telemetry.NetworkLatenc < 0)
                throw new ArgumentOutOfRangeException(nameof(telemetry.NetworkLatenc));
        }

    }
}
