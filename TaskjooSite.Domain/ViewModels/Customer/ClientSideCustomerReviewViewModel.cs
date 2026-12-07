namespace TaskjooSite.Domain.ViewModels.Customer;

public class ClientSideCustomerReviewViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? ImageName { get; set; }
    public string? Review { get; set; }    
    public string? TitleOfCustomer { get; set; }
    public bool ShowInMainPage { get; set; }

}