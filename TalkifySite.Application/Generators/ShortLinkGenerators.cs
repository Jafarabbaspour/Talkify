namespace TalkifySite.Application.Generators;  

public static class ShortLinkGenerators
{
        private static readonly char[] Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private static readonly char[] AlphaNumeric = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();
        private static readonly Random Random = new();

        public static string GenerateShortLink()
        {
            char first = Letters[Random.Next(Letters.Length)];

            var rest = new char[4];
            for (int i = 0; i < rest.Length; i++)
            {
                rest[i] = AlphaNumeric[Random.Next(AlphaNumeric.Length)];
            }

            return first + new string(rest);
        }

        /// <summary>Tracking code of an order or wallet transaction: a letter, then 7 letters or digits.</summary>
        public static string GenerateBuyPlanTrackingCode()
        {
            return string.Create(8, 0, (span, _) =>
            {
                span[0] = Letters[Random.Shared.Next(Letters.Length)];
                for (var i = 1; i < span.Length; i++)
                    span[i] = AlphaNumeric[Random.Shared.Next(AlphaNumeric.Length)];
            });
        }
}
