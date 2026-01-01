using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using System;

[Route("api/[controller]")]
[ApiController]
public class KamsController : ControllerBase
{
    private readonly MyAppDBContext _Context;

    public KamsController(MyAppDBContext context)
    {
        _Context = context;
    }

    /* [HttpPost]
     public async Task<IActionResult> Login([FromBody] KgidLogin userLogin)
     {
         if (userLogin == null || string.IsNullOrEmpty(userLogin.UserName) || string.IsNullOrEmpty(userLogin.Password) || string.IsNullOrEmpty(userLogin.Department_ID))
         {
             return BadRequest("Please provide username and password.");
         }

         try
         {
             var user = await GetUser(userLogin.UserName, userLogin.Password,userLogin.Department_ID);
             if (user == null)
             {
                 return BadRequest("Invalid username.");
             }

             if (user.Password != userLogin.Password)
             {
                 return BadRequest("Invalid password.");
             }
             if (user.Department_ID != userLogin.Department_ID)
             {
                 return BadRequest("Invalid Department_ID.");
             }
             return Ok(new
             {
                 StatusMessage = "Success",
                 StatusCode = "1",
                 Message = "Login successfully"
             });

         }
         catch (Exception ex)
         {
             return BadRequest(new
             {
                 StatusMessage = "Failure",
                 StatusCode = "0",
                 Message = "Invalid username or password"
             });

         }
     }
     private async Task<KgidLogin> GetUser(string username, string password,string Department_ID)
     {
         return await _Context.kgidLogins.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password && u.Department_ID == Department_ID);
     }
 */
    /*[HttpPost("kgid")]
    public IActionResult Post(apidis model)
    {
        try
        {
            _Context.Add(model);
            _Context.SaveChanges();
            return Ok(new
            {
                StatusMessage = "Success",
                StatusCode = 1,
                Message = "Department details successfully",
            });
        }
        catch (Exception ex)
        {

            return BadRequest(new
            {
                StatusMessage = "Failure",
                StatusCode = 0,
                Message = "error reason",
            });
        }
    }*/

    /*[HttpGet]
    public IActionResult Get()
    {
        try
        {
            var Names = _Context.kamskgid.ToList();
            if (Names.Count == 0)
            {
                return NotFound("kgid not available.");
            }
            return Ok(Names);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }

    }*/

    /* [HttpGet("Grievance_Name")]
     public IActionResult Getgiv()
     {
         try
         {
             var Names = _Context.givs.ToList();
             if (Names.Count == 0)
             {
                 return NotFound("kgid not available.");
             }
             return Ok(Names);
         }
         catch (Exception ex)
         {

             return BadRequest(ex.Message);
         }

     }*/

    /* [HttpPost("kgidpost")]
     public IActionResult Post(kamsapi model)
     {
         try
         {
             _Context.Add(model);
             _Context.SaveChanges();
             return Ok(new
             {
                 StatusMessage = "Success",
                 StatusCode = 1,
                 Message = "Department details successfully",
             });
         }
         catch (Exception ex)
         {

             return BadRequest(new
             {
                 StatusMessage = "Failure",
                 StatusCode = 0,
                 Message = "error reason",
             });
         }
     }*/


    [HttpPost("kgid_No")]
    public IActionResult GetByAadhar([FromBody] kgidRequest request)
    {
        try
        {
            Console.WriteLine($"Fetching record with kgid_No: {request.kgid_No}");

            // Fetch the record from the database
            var raj = _Context.kamss.FirstOrDefault(u => u.kgid_No == request.kgid_No);

            // If no record found, return success with "Kgid Not Found"
            if (raj == null)
            {
                Console.WriteLine($"No record found with kgid_No: {request.kgid_No}");
                return Ok(new
                {
                    responseCode = 200,
                    responsDisc = "Kgid Not Found"
                });
            }

            Console.WriteLine($"Record found: {raj}");

            // Return success response with record details
            var response = new
            {
                _responseCode = 200,
                _responsdisc = "Success",
                raj.kgid_No,
                raj.Emp_Name,
                raj.Designation,
                raj.DOB,
                raj.Department_FullName,
                raj.Address_of_office,
                raj.Class_of_official,
                raj.Mobile_number,
                raj.Residencial_Address,
                raj.Email_Address,
                raj.Ddo_code,
                raj.Ddo_name,
                raj.Ddo_Kgid_no,
                raj.Photo,
                raj.NIN_Number,
                raj.Latitude,
                raj.Longitude,
                raj.hash_of_aadhar
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");

            // Return error response with HTTP 200 status
            return Ok(new
            {
                responseCode = 400,
                responsDisc = "An error occurred",
                error = ex.Message
            });
        }
    }


    [HttpPost("non_kgid_No")]
    public IActionResult nonkgid([FromBody] kgidRequest request)
    {
        try
        {
            Console.WriteLine($"Fetching record with kgid_No: {request.kgid_No}");

            // Fetch the record from the database
            var raj = _Context.nonkamsapis.FirstOrDefault(u => u.kgid_No == request.kgid_No);

            // If no record found, return success with "Kgid Not Found"
            if (raj == null)
            {
                Console.WriteLine($"No record found with kgid_No: {request.kgid_No}");
                return Ok(new
                {
                    responseCode = 200,
                    responsDisc = "Kgid Not Found"
                });
            }

            Console.WriteLine($"Record found: {raj}");

            // Return success response with record details
            var response = new
            {
                _responseCode = 200,
                _responsdisc = "Success",
                raj.kgid_No,
                raj.Emp_Name,
                raj.Designation,
                raj.DOB,
                raj.Department_FullName,
                raj.Address_of_office,
                raj.Class_of_official,
                raj.Mobile_number,
                raj.Residencial_Address,
                raj.Email_Address,
                raj.Ddo_code,
                raj.Ddo_name,
                raj.Ddo_Kgid_no,
                raj.Photo,
                raj.NIN_Number,
                raj.Latitude,
                raj.Longitude,
                raj.hash_of_aadhar
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");

            // Return error response with HTTP 200 status
            return Ok(new
            {
                responseCode = 400,
                responsDisc = "An error occurred",
                error = ex.Message
            });
        }
    }


    /*[HttpGet("all")]
    public IActionResult GetAllRecords(string? kgid_No = null, string? Emp_Name = null, string? DOB = null, string? Designation = null, string? Department_FullName = null,
    string? Address_of_office = null, string? Class_of_official = null, string? Mobile_number = null, string? Residencial_Address = null, string? Latitude = null, string? Longitude = null)
    {
        try
        {
            // Fetch all records from the database
            var records = _Context.kamss.AsQueryable();

            // Apply filters if parameters are provided
            if (!string.IsNullOrEmpty(kgid_No))
            {
                records = records.Where(r => r.kgid_No == kgid_No);
            }
            if (!string.IsNullOrEmpty(Emp_Name))
            {
                records = records.Where(r => r.Emp_Name.Contains(Emp_Name));
            }
            if (!string.IsNullOrEmpty(DOB))
            {
                records = records.Where(r => r.DOB == DOB);
            }
            if (!string.IsNullOrEmpty(Designation))
            {
                records = records.Where(r => r.Designation.Contains(Designation));
            }
            if (!string.IsNullOrEmpty(Department_FullName))
            {
                records = records.Where(r => r.Department_FullName.Contains(Department_FullName));
            }
            if (!string.IsNullOrEmpty(Address_of_office))
            {
                records = records.Where(r => r.Address_of_office.Contains(Address_of_office));
            }
            if (!string.IsNullOrEmpty(Class_of_official))
            {
                records = records.Where(r => r.Class_of_official.Contains(Class_of_official));
            }
            if (!string.IsNullOrEmpty(Mobile_number))
            {
                records = records.Where(r => r.Mobile_number == Mobile_number);
            }
            if (!string.IsNullOrEmpty(Residencial_Address))
            {
                records = records.Where(r => r.Residencial_Address.Contains(Residencial_Address));
            }
            if (!string.IsNullOrEmpty(Latitude))
            {
                records = records.Where(r => r.Latitude == Latitude);
            }
            if (!string.IsNullOrEmpty(Longitude))
            {
                records = records.Where(r => r.Longitude == Longitude);
            }

            // Convert to a list and return
            var result = records.Select(record => new
            {
                record.kgid_No,
                record.Emp_Name,
                record.Designation,
                record.DOB,
                record.Department_FullName,
                record.Address_of_office,
                record.Class_of_official,
                record.Mobile_number,
                record.Residencial_Address,
                record.Email_Address,
                record.Ddo_code,
                record.Ddo_name,
                record.Ddo_Kgid_no,
                record.Photo,
                record.NIN_Number,
                record.Latitude,
                record.Longitude
            }).ToList();

            return Ok(new
            {
                responseCode = 200,
                responseDescription = "Success",
                data = result
            });
        }
        catch (Exception ex)
        {
            // Log the exception using a proper logging framework
            Console.WriteLine($"An error occurred: {ex.Message}");

            return StatusCode(500, new
            {
                responseCode = 500,
                responseDescription = "An internal server error occurred",
                error = ex.Message
            });
        }
    }

    [HttpPost("kgid_update")]
     public IActionResult Put(kamsapi model)
     {
         if (model == null || string.IsNullOrWhiteSpace(model.kgid_No))
         {
             if (model == null)
             {
                 return BadRequest("Model data is invalid.");
             }
             else if (string.IsNullOrWhiteSpace(model.kgid_No))
             {
                 return BadRequest("kgid_No is invalid or empty.");
             }
         }
         try
         {
             var name = _Context.kamss.Find(model.kgid_No);
             if (name == null)
             {
                 return BadRequest($"kamss not found with id {model.kgid_No}");
             }
             name.kgid_No = model.kgid_No;
             name.Department_FullName = model.Department_FullName;
             name.Designation = model.Designation;
             name.Emp_Name = model.Emp_Name;
             name.DOB = model.DOB;
             name.Mobile_number = model.Mobile_number;
             name.Address_of_office = model.Address_of_office;
             name.NIN_Number = model.NIN_Number;
             name.Latitude = model.Latitude;
             name.Longitude = model.Longitude;
             name.Class_of_official = model.Class_of_official;
             name.Residencial_Address = model.Residencial_Address;
             name.Email_Address = model.Email_Address;
             name.Ddo_code = model.Ddo_code;
             name.Ddo_name = model.Ddo_name;
             name.Ddo_Kgid_no = model.Ddo_Kgid_no;
             name.Photo = model.Photo;
             name.hash_of_aadhar = model.hash_of_aadhar;
             _Context.SaveChanges();
             return Ok("kamss details updated..");
         }
         catch (Exception ex)
         {

             return BadRequest(ex.Message);
         }
     }*/

    [HttpPost("getByAadhar")]
     public IActionResult GetByAadhar([FromBody] AadharRequest request)
     {
         try
         {
             Console.WriteLine($"Fetching record with hash_of_aadhar: {request.hash_of_aadhar}");

             // Fetch the record from the database
             var raj = _Context.kamss.FirstOrDefault(u => u.hash_of_aadhar == request.hash_of_aadhar);

             // If no record found, return success with "Kgid Not Found"
             if (raj == null)
             {
                 Console.WriteLine($"No record found with hash_of_aadhar: {request.hash_of_aadhar}");
                 return Ok(new
                 {
                     responseCode = 200,
                     responseDesc = "hash_of_aadhar Not Found"
                 });
             }

             Console.WriteLine($"Record found: {raj}");

             // Return success response with record details
             var response = new
             {
                 _responseCode = 200,
                 _responsdisc = "Success",
                 raj.kgid_No,
                 raj.Emp_Name,
                 raj.Designation,
                 raj.DOB,
                 raj.Department_FullName,
                 raj.Address_of_office,
                 raj.Class_of_official,
                 raj.Mobile_number,
                 raj.Residencial_Address,
                 raj.Email_Address,
                 raj.Ddo_code,
                 raj.Ddo_name,
                 raj.Ddo_Kgid_no,
                 raj.Photo,
                 raj.NIN_Number,
                 raj.Latitude,
                 raj.Longitude,
                 raj.hash_of_aadhar
             };

             return Ok(response);
         }
         catch (Exception ex)
         {
             Console.WriteLine($"An error occurred: {ex.Message}");

             // Return error response with HTTP 200 status
             return Ok(new
             {
                 responseCode = 400,
                 responseDesc = "An error occurred",
                 error = ex.Message
             });
         }
     }

    /*[HttpGet]
    public IActionResult GetPaginatedData(int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            // Calculate the number of records to skip based on the current page and page size
            var skip = (pageNumber - 1) * pageSize;

            // Fetch the paginated data from the database
            var data = _Context.kamss
                .Skip(skip)          // Skip records based on the page
                .Take(pageSize)      // Take only the records for the current page
                .ToList();           // Execute the query and get the data

            // Check if data is found
            if (data == null || data.Count == 0)
            {
                return NotFound(new
                {
                    responseCode = 200,
                    responseDesc = "No records found"
                });
            }

            // Get the total number of records for pagination
            var totalRecords = _Context.kamss.Count();

            // Return the paginated response
            var response = new
            {
                responseCode = 200,
                responseDesc = "Success",
                data = data,
                totalRecords = totalRecords,  // Include the total number of records
                pageNumber = pageNumber,
                pageSize = pageSize,
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize)  // Calculate total pages
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                responseCode = 400,
                responseDesc = "An error occurred",
                error = ex.Message
            });
        }
    }
*/

}
