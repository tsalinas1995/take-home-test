using Fundo.Applications.Domain.Entities;
using Fundo.Applications.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundo.Applications.Infrastructure.Seeds
{
    public class InitialSeeds
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Applicants.Any())
            {
                var applicants = new List<Applicant>
                    {
                        new Applicant { Name = "Tomas Salinas", Email = "tomas@loans.com" },
                        new Applicant { Name = "Antonio Garcia", Email = "antonio@loans.com" },
                    };

                context.Applicants.AddRange(applicants);
                context.SaveChanges();

                var loans = new List<Loan>
                    {
                        new Loan { Amount = 10000, CurrentBalance = 8000, Status = LoanStatus.Active, ApplicantId = applicants[0].Id },
                        new Loan { Amount = 5000, CurrentBalance = 0, Status = LoanStatus.Paid, ApplicantId = applicants[1].Id }
                    };

                context.Loans.AddRange(loans);
                context.SaveChanges();
            }
        }
    }
}
