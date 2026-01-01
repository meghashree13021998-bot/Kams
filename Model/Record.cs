using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kamsproject.Model
{
    public class Record
    {
        [Key]
        public string kgid_No { get; set; }
        [Required]
        public string Emp_Name { get; set; }
        public string? Mobile_number { get; set; }
        [Required]
        public string DOB { get; set; }  
        public string? Class_of_official { get; set; }
        public string? NIN_Number { get; set; }
        public string? Residencial_Address { get; set; }
        public string? Email_Address { get; set; }
        public string? Ddo_code { get; set; }
        public string? Department_FullName { get; set; }
        public string? Designation { get; set; }
        public string? Office_name_as_per_Organogram { get; set; }
        public string? Office_Id_Organogram { get; set; }
        public string? Address_of_office { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? Ddo_name { get; set; }
        public string? Ddo_Kgid_no { get; set; }
        public string? Photo { get; set; }
        public string? hash_of_aadhar { get; set; }
        public string? Department_ID { get; set; }
        public string? District { get; set; }
        public string? Taluk { get; set; }
        public string? Dash_Type { get; set; }
        public string? Active { get; set; }
    }

}
