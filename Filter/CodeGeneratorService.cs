using Kamsproject.Model;
using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using System.Linq;

namespace Kamsproject.Filter
{
    public class CodeGeneratorService
    {
        /* private readonly MyAppDBContext _context;
         private const string Prefix = "CEG";

         public CodeGeneratorService(MyAppDBContext context) // Correct constructor
         {
             _context = context;
         }

         public string GenerateNextCode()
         {
             int nextNumber = 1;

             var lastRecord = _context.Records
                                       .OrderByDescending(r => r.Id)
                                       .FirstOrDefault();

             if (lastRecord != null && lastRecord.Code.StartsWith(Prefix))
             {
                 string numericPart = lastRecord.Code.Substring(Prefix.Length);
                 if (int.TryParse(numericPart, out int lastNumber))
                 {
                     nextNumber = lastNumber + 1;
                 }
             }

             return $"{Prefix}{nextNumber.ToString("D3")}";
         }

         public void AddRecord()
         {
             var newRecord = new Record
             {
                 Code = GenerateNextCode()
             };

             _context.Records.Add(newRecord);
             _context.SaveChanges();
         }*/

        /* private readonly MyAppDBContext _context;
         private const string CodePrefix = "CEG";

         public CodeGeneratorService(MyAppDBContext context)
         {
             _context = context;
         }

         public async Task<Record> CreateNewRecordAsync(string name)
         {
             string newCode = await GenerateNextCodeAsync();

             var newRecord = new Record
             {
                 Code = newCode,
                 name = name
             };

             _context.Records.Add(newRecord);
             await _context.SaveChangesAsync();

             return newRecord;
         }

         private async Task<string> GenerateNextCodeAsync()
         {
             int nextNumber = 1;

             var lastRecord = await _context.Records
                                             .OrderByDescending(r => r.Id)
                                             .FirstOrDefaultAsync();

             if (lastRecord != null && lastRecord.Code.StartsWith(CodePrefix))
             {
                 string numericPart = lastRecord.Code.Substring(CodePrefix.Length);
                 if (int.TryParse(numericPart, out int lastNumber))
                 {
                     nextNumber = lastNumber + 1;
                 }
             }

             return $"{CodePrefix}{nextNumber:D3}";
         }
     }*/


        /*private readonly MyAppDBContext _context;
        private const string CodePrefix = "CEG"; // Prefix for the code

        public CodeGeneratorService(MyAppDBContext context)
        {
            _context = context;
        }

        *//*public async Task<Record> CreateNewRecordAsync(string name)
        {
            // Generate a unique new code
            string newCode = await GenerateNextCodeAsync();

            // Check if a record with the same code already exists
            var existingRecord = await _context.Records
                                               .FirstOrDefaultAsync(r => r.Code == newCode);

            if (existingRecord != null)
            {
                return existingRecord;
            }

            // Create a new record
            var newRecord = new Record
            {
                Code = newCode,
                Name = name
            };

            _context.Records.Add(newRecord);
            await _context.SaveChangesAsync();

            return newRecord;
        }*//*

        public async Task<Record> CreateNewRecordAsync(string name)
        {
            string newCode = await GenerateNextCodeAsync();

            // Check for an existing record with the same Code
            var existingRecord = await _context.Records.FirstOrDefaultAsync(r => r.Code == newCode);

            if (existingRecord != null)
            {
                return existingRecord;
            }

            var newRecord = new Record
            {
                Code = newCode,
                Name = name
            };

            // Save the record
            _context.Records.Add(newRecord);
            await _context.SaveChangesAsync();

            return newRecord;
        }

        private async Task<string> GenerateNextCodeAsync()
        {
            int nextNumber = 1;

            // Get the latest record by code, ordered in descending order
            var lastRecord = await _context.Records
                                            .OrderByDescending(r => r.Code)
                                            .FirstOrDefaultAsync();

            if (lastRecord != null && lastRecord.Code.StartsWith(CodePrefix))
            {
                string numericPart = lastRecord.Code.Substring(CodePrefix.Length);
                if (int.TryParse(numericPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{CodePrefix}{nextNumber:D3}";
        }*/
        /*public string GenerateKuid()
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
        }*/

        // Service method for KUID generation
        private static readonly Random _random = new Random();

        public string GenerateKuid(string name, DateTime dateOfBirth)
        {
            // Extract last two digits of birth year
            string yearPart = dateOfBirth.Year.ToString().Substring(2);

            // Extract birth month (two digits)
            string monthPart = dateOfBirth.Month.ToString("D2");

            // Get first two letters of name (fallback to "XX" if too short)
            string namePart = name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "XX";

            // Generate one random alphabet character
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char randomLetter = letters[_random.Next(letters.Length)];

            // Generate one random alphanumeric character
            const string alphanumeric = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char randomAlphanumeric = alphanumeric[_random.Next(alphanumeric.Length)];

            //   int uniqueNumber = _random.Next(100000, 999999);

            Random rnd = new Random();
            string code = rnd.Next(0, 1000000).ToString("D6"); // 6-digit unique code
            // Format: XXYYA99X   AB66903W
         
            //  return $"{namePart}{yearPart}{randomLetter}{monthPart}{randomAlphanumeric}";  till 19-06-2025
            return $"{namePart}{yearPart}{code}";

            //AB66M7090940
            //AB663069064
        }

      




    }
}



