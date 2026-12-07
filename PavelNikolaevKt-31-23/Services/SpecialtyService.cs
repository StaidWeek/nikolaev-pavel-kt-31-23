using PavelNikolaevKt_31_23.Database;
using PavelNikolaevKt_31_23.Interfaces;
using PavelNikolaevKt_31_23.Models;

namespace PavelNikolaevKt_31_23.Services
{
    public class SpecialtyService : ISpecialtyService
    {
        private readonly UniversityDbContext _context;
        public SpecialtyService(UniversityDbContext context) => _context = context;

        public async Task<Specialty> AddSpecialtyAsync(Specialty specialty, CancellationToken token)
        {
            _context.Specialties.Add(specialty);
            await _context.SaveChangesAsync(token);
            return specialty;
        }
    }
}