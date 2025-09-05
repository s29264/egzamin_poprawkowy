using s29264_egzamin.DTOs;

namespace s29264_egzamin.Services.Interfaces
{
    public interface IVisitService
    {
        Task<int> CreateVisitAsync(CreateVisitDto dto, CancellationToken ct = default);
    }
}
