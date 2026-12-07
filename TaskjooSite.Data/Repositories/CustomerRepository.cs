using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Customer;

namespace TaskjooSite.Data.Repositories;

public class CustomerRepository(TaskjooSiteDbContext context) : EfRepository<Customer>(context), ICustomerRepository
{
}