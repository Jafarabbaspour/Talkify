using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.Subscribe;

public class AddSubscriberViewModel
{
    public string Email { get; set; }
}