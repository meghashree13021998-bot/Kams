namespace Kamsproject.Filter
{
    public class KuidGenerator
    {
        public string GenerateKuid()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var stringChars = new char[5];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new string(stringChars);
            int _min = 0;
            int _max = 9999;
            int num = random.Next(_min, _max);
            var kuid = finalString + num.ToString("D4");

            return "V" + kuid;
        }
        public string GenerateKuid(string name, DateTime dateOfBirth)
        {
            var random = new Random();

            // Get the last 2 digits of the birth year
            string yearPart = dateOfBirth.Year.ToString().Substring(2);

            // Get the first 2 letters of the name (if available)
            string namePart = name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "XX";

            // Generate a 4-character random part (letters and numbers)
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string randomPart = new string(Enumerable.Range(0, 4)
                                                     .Select(_ => chars[random.Next(chars.Length)])
                                                     .ToArray());

            // Combine and ensure exactly 8 characters by combining components
            string kuid = $"{namePart}{yearPart}{randomPart}".Substring(0, 8);

            return kuid;
        }

    }
}
