using System.ComponentModel.DataAnnotations;

namespace Fundo.Applications.WebApi.Dto
{
    public class LoanDto
    {
        public int Id { get; set; }
        [Required]
        [Range(1, 1000000)]
        public decimal? Amount { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? CurrentBalance { get; set; }
        [Required]
        [Range(0, 1)]
        public string Status { get; set; } = "Active";
        public int ApplicantId { get; set; }
        [Required]
        public string ApplicantName { get; set; }
        [Range(1, 1000000)]
        public decimal? Payment { get; set; }
    }
}
