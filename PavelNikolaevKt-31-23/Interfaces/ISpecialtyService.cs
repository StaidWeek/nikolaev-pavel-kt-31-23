using PavelNikolaevKt_31_23.Models;

namespace PavelNikolaevKt_31_23.Interfaces
{
    public interface ISpecialtyService
    {
        Task<Specialty> AddSpecialtyAsync(Specialty specialty, CancellationToken token);
    }
}
