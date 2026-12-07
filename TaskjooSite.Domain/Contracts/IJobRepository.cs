using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Domain.Contracts;

public interface IJobRepository:IEfRepository<JobOpportunity>;