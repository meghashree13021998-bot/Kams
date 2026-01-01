using Kamsproject.Filter;
using Kamsproject.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Kamsproject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecordController : ControllerBase
    {
        private readonly CodeGeneratorService _codeGeneratorService;
        private readonly MyAppDBContext _context;

        public RecordController(CodeGeneratorService codeGeneratorService, MyAppDBContext context)
        {
            _codeGeneratorService = codeGeneratorService;
            _context = context;
        }




        //final

        [HttpPost]
        public async Task<IActionResult> AddRecord1([FromBody] Record record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.Emp_Name) || string.IsNullOrWhiteSpace(record.DOB))
            {
                return BadRequest("Name and Date of Birth are required.");
            }

            // Try parsing the date from different formats
            if (!DateTime.TryParseExact(record.DOB, new[] { "dd-MM-yyyy", "yyyy-MM-dd" },
                                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
            {
                return BadRequest("Invalid date format. Use 'YYYY-MM-DD' or 'DD-MM-YYYY'.");
            }

            // Extract only the first meaningful name (e.g., "bhanu" from "k n bhanu prakash reddy", "sachin" from "sachin c")
            string firstName = ExtractFirstName1(record.Emp_Name);

            // Generate a unique KUID without spaces
            string kuid;
            do
            {
                kuid = _codeGeneratorService.GenerateKuid(firstName, dob).Replace(" ", ""); // Remove spaces
            }
            while (await _context.Records.AnyAsync(r => r.kgid_No == kuid));

            record.kgid_No = kuid;

            try
            {
                // Save to the database
                _context.Records.Add(record);
                await _context.SaveChangesAsync();
                return Ok(new { Code = record.kgid_No, Name = record.Emp_Name });
            }
            catch (DbUpdateException dbEx) when (dbEx.InnerException?.Message.Contains("PRIMARY KEY constraint") == true)
            {
                return Conflict("Duplicate entry detected. A record with this code already exists.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        private string ExtractFirstName1(string fullName)
        {
            // Replace dots with spaces and trim extra spaces
            string cleanedName = fullName.Replace(".", " ").Trim();

            // Split into words
            var nameParts = cleanedName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Loop through parts and find the first valid name with more than one character
            foreach (var part in nameParts)
            {
                if (!string.IsNullOrWhiteSpace(part) && part.Length > 2)
                {
                    return part; // Return the first meaningful name
                }
            }

            return fullName; // Default to full name if no valid part found
        }







        /*      [HttpGet]
              public async Task<ActionResult<IEnumerable<Record>>> GetRecords()
              {
                  _context.ChangeTracker.Clear(); // Ensure fresh data is fetched
                  //var records = await _context.Records.ToListAsync();
                  var records = _context.Records.AsNoTracking().ToList();

                  if (!records.Any())
                  {
                      return NotFound("No valid records found.");
                  }

                  bool isUpdated = false;

                  foreach (var record in records)
                  {
                      if (string.IsNullOrEmpty(record.Code) || record.Code.Length != 10)
                      {
                          if (string.IsNullOrEmpty(record.DateOfBirth))
                          {
                              return BadRequest($"Invalid DateOfBirth for record: {record.Name}");
                          }

                          // Try parsing DateOfBirth
                          if (!DateTime.TryParseExact(record.DateOfBirth, new[] { "dd-MM-yyyy", "yyyy-MM-dd" },
                                                      CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
                          {
                              return BadRequest($"Invalid DateOfBirth format for record: {record.Name}");
                          }

                          // Extract only the first meaningful name (e.g., "bhanu" from "k n bhanu prakash reddy", "sachin" from "sachin c")
                          string firstName = ExtractFirstName(record.Name);

                          // Generate a new unique Code without spaces
                          string newCode;
                          do
                          {
                              newCode = _codeGeneratorService.GenerateKuid(firstName, dob).Replace(" ", ""); // Remove spaces

                          } while (await _context.Records.AnyAsync(r => r.Code == newCode)); // Ensure unique Code

                          // Create a new record with the new Code but copy other properties
                          var newRecord = new Record
                          {
                              Code = newCode,
                              Name = record.Name,
                              DateOfBirth = record.DateOfBirth,
                              Emp_Number = record.Emp_Number,
                              Project_Name = record.Project_Name,
                              Employee_Designation = record.Employee_Designation ,
                              District = record.District ,
                              Taluk = record.Taluk,
                              FacilityName = record.FacilityName,
                              Latitude = record.Latitude,
                              Logitude = record.Logitude,
                              Reporting_officerName = record.Reporting_officerName   ,
                              RO_Kgid = record.RO_Kgid,
                              RO_MobileNumber    = record.RO_MobileNumber,
                              RO_Email = record.RO_Email
                          };

                          _context.Records.Add(newRecord);
                          _context.Records.Remove(record); // Remove old record
                          isUpdated = true;
                      }
                  }

                  // Save changes if any update happened
                  if (isUpdated)
                  {
                      try
                      {
                          await _context.SaveChangesAsync();
                      }
                      catch (DbUpdateConcurrencyException ex)
                      {
                          return Conflict($"Concurrency error: {ex.Message}");
                      }
                  }

                  return Ok(await _context.Records.ToListAsync()); // Return updated data
              }

              private string ExtractFirstName(string fullName)
              {
                  // Replace dots with spaces and trim extra spaces
                  string cleanedName = fullName.Replace(".", " ").Trim();

                  // Split into words
                  var nameParts = cleanedName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                  // Loop through parts and find the first valid name with more than one character
                  foreach (var part in nameParts)
                  {
                      if (!string.IsNullOrWhiteSpace(part) && part.Length > 2)
                      {
                          return part; // Return the first meaningful name
                      }
                  }

                  return fullName; // Default to full name if no valid part found
              }*/




        [HttpGet]
        public async Task<ActionResult<IEnumerable<Record>>> GetRecords()
        {
            _context.ChangeTracker.Clear(); // Ensure fresh data is fetched

            var records = _context.Records.AsNoTracking().ToList();

            if (!records.Any())
            {
                return NotFound("No valid records found.");
            }

            bool isUpdated = false;

            foreach (var record in records)
            {
                // Skip valid records
                if (!string.IsNullOrEmpty(record.kgid_No) && record.kgid_No.Length == 10)
                    continue;

                if (string.IsNullOrEmpty(record.DOB))
                {
                    return BadRequest($"Invalid DateOfBirth for record: {record.Emp_Name}");
                }

                if (!DateTime.TryParseExact(record.DOB, new[] { "dd-MM-yyyy", "yyyy-MM-dd" },
                                            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
                {
                    return BadRequest($"Invalid DateOfBirth format for record: {record.Emp_Name}");
                }

                string firstName = ExtractFirstName(record.Emp_Name);

                // Generate unique Code
                string newCode;
                do
                {
                    newCode = _codeGeneratorService.GenerateKuid(firstName, dob).Replace(" ", "");
                } while (await _context.Records.AnyAsync(r => r.kgid_No == newCode));

                // Check if an identical record with the same newCode already exists
                var existing = await _context.Records
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.kgid_No == newCode);

                // If record with this code already exists and all fields match, skip update
                if (existing != null &&
                    existing.Emp_Name == record.Emp_Name &&
                    existing.DOB == record.DOB &&
                    existing.Mobile_number == record.Mobile_number &&
                    existing.Class_of_official == record.Class_of_official &&
                    existing.NIN_Number == record.NIN_Number &&
                    existing.Residencial_Address == record.Residencial_Address &&
                    existing.Email_Address == record.Email_Address &&
                    existing.Ddo_code == record.Ddo_code &&
                    existing.Department_FullName == record.Department_FullName &&
                    existing.Designation == record.Designation &&
                    existing.Office_name_as_per_Organogram == record.Office_name_as_per_Organogram &&
                    existing.Office_Id_Organogram == record.Office_Id_Organogram &&
                    existing.Address_of_office == record.Address_of_office &&
                    existing.Latitude == record.Latitude &&
                    existing.Longitude == record.Longitude &&
                    existing.Ddo_name == record.Ddo_name &&
                    existing.Ddo_Kgid_no == record.Ddo_Kgid_no &&
                    existing.Photo == record.Photo &&
                    existing.hash_of_aadhar == record.hash_of_aadhar &&
                    existing.Department_ID == record.Department_ID &&
                    existing.District == record.District &&
                    existing.Taluk == record.Taluk)
                {
                    continue; // no change, skip
                }

                // Add new record with new code
                var newRecord = new Record
                {
                    kgid_No = newCode,
                    Emp_Name = record.Emp_Name,
                    DOB = record.DOB,
                    Mobile_number = record.Mobile_number,
                    Class_of_official = record.Class_of_official,
                    NIN_Number = record.NIN_Number,
                    Residencial_Address = record.Residencial_Address,
                    Email_Address = record.Email_Address,
                    Ddo_code = record.Ddo_code,
                    Department_FullName = record.Department_FullName,
                    Designation = record.Designation,
                    Office_name_as_per_Organogram = record.Office_name_as_per_Organogram,
                    Office_Id_Organogram = record.Office_Id_Organogram,
                    Address_of_office = record.Address_of_office,
                    Latitude = record.Latitude,
                    Longitude = record.Longitude,
                    Ddo_name = record.Ddo_name,
                    Ddo_Kgid_no = record.Ddo_Kgid_no,
                    Photo = record.Photo,
                    hash_of_aadhar = record.hash_of_aadhar,
                    Department_ID = record.Department_ID,
                    District = record.District,
                    Taluk = record.Taluk,
                    Dash_Type = record.Dash_Type,
                    Active=record.Active

                };

                _context.Records.Add(newRecord);
                _context.Records.Remove(record); // Remove the old one with missing/invalid code
                isUpdated = true;
            }

            if (isUpdated)
            {
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    return Conflict($"Concurrency error: {ex.Message}");
                }
            }

            return Ok(await _context.Records.AsNoTracking().ToListAsync()); // Return updated data
        }

        // Helper to extract first name
        private string ExtractFirstName(string fullName)
        {
            string cleanedName = fullName.Replace(".", " ").Trim();
            var nameParts = cleanedName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in nameParts)
            {
                if (!string.IsNullOrWhiteSpace(part) && part.Length > 2)
                {
                    return part;
                }
            }
            return fullName;
        }



        // GET: api/Record/{code}
        /*[HttpGet("{code}")]
        public async Task<ActionResult<Record>> GetRecordByCode(string code)
        {
            var record = await _context.Records.FirstOrDefaultAsync(r => r.Code == code);

            if (record == null)
            {
                return NotFound($"Record with Code {code} not found.");
            }

            return Ok(record);
        }*/
    }
}
