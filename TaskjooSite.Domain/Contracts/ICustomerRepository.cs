using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Customer;

namespace TaskjooSite.Domain.Contracts;

public interface ICustomerRepository:IEfRepository<Customer>
{
    
}