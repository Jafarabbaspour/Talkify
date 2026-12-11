namespace TalkifySite.Application.Extensions;

public static class MoneyExtensions
{
    public static string ToToman(this decimal price)
        => price.ToString("#,0 تومان ");

    public static string ToToman(this int price)
        => price.ToString("#,0 تومان ");

    public static decimal ConvertToRial(this decimal price)
    {
        return price * 10;
    }

    // public static string ToRial(this double price)
    //     => price.ToString("#,0 ریال ");
    //
    // public static string ToRial(this int price)
    //     => price.ToString("#,0 ریال ");

}