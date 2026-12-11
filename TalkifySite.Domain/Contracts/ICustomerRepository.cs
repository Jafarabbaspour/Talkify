using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Customer;

namespace TalkifySite.Domain.Contracts;

public interface ICustomerRepository:IEfRepository<Customer>
{
    
}