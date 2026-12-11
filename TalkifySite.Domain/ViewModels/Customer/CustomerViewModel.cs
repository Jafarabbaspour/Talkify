using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Customer;

public class CustomerViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ImageName { get; set; }
    public IFormFile? ImageFile { get; set; }
    public string? Url { get; set; }
}

public class ClientSideCustomerViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ImageName { get; set; }
    public string? Url { get; set; }
}