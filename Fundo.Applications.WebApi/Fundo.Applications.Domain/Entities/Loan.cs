using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundo.Applications.Domain.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public decimal? Amount { get; set; }
        public decimal? CurrentBalance { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Active;
        public int ApplicantId { get; set; }
        public Applicant? Applicant { get; set; }
    }

    public enum LoanStatus
    {
        [Description("active")]
        Active,
        [Description("paid")]
        Paid
    }
}
