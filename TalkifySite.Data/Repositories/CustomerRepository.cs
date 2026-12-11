using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Customer;

namespace TalkifySite.Data.Repositories;

public class CustomerRepository(TalkifySiteDbContext context) : EfRepository<Customer>(context), ICustomerRepository
{
}