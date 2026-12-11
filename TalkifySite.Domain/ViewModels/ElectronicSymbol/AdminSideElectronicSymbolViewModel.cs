namespace TalkifySite.Domain.ViewModels.ElectronicSymbol;

public class AdminSideElectronicSymbolViewModel
{
    public short Id { get; set; }

    public string Title { get; set; }
    
    public string Url { get; set; }
    
    public string Image { get; set; }

    public short Order { get; set; }

    public bool IsDeleted { get; set; }
}