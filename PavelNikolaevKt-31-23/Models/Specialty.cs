using System.Text.RegularExpressions;

namespace PavelNikolaevKt_31_23.Models
{
    public class Specialty
    {
        public int SpecialtyId { get; set; }

        public string? Title { get; set; }

        public string? Code { get; set; }

        public bool IsValidCode()
        {
            if (string.IsNullOrWhiteSpace(Code)) return false;
            // Регулярное выражение: 2 цифры, точка, 2 цифры, точка, 2 цифры
            return Regex.IsMatch(Code, @"^\d{2}\.\d{2}\.\d{2}$");
        }
    }
}