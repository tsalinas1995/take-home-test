using Fundo.Applications.Domain.Entities;
using Fundo.Applications.Domain.Services;
using Fundo.Applications.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundo.Applications.Infrastructure.Services
{
    public class ApplicantService : ServiceBase<Applicant>, IApplicantService
    {
        public ApplicantService(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
