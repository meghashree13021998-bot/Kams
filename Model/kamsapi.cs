using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class kamsapi
{
    [Key] // This makes kgid_No the primary key
    public string? kgid_No { get; set; }
    public string? Department_FullName { get; set; }
    public string? Designation { get; set; }
    public string? Emp_Name { get; set; }
    public string? DOB { get; set; }
    public string? Mobile_number { get; set; }
    public string? Address_of_office { get; set; }
    public string? NIN_Number { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? Class_of_official { get; set; }
    public string? Residencial_Address { get; set; }
    public string? Email_Address { get; set; }
    public string? Ddo_code { get; set; }
    public string? Ddo_name { get; set; }
    public string? Ddo_Kgid_no { get; set; }
    public string? Photo { get; set; }
    public string? hash_of_aadhar { get; set; }

    // Static parameters, not mapped to the database
    [NotMapped]
    public int? _ResponseCode { get; set; }

    [NotMapped]
    public string? _responsdisc { get; set; }
  

}


public class nonkamsapi
{
    [Key] // This makes kgid_No the primary key
    public string? kgid_No { get; set; }
    public string? Department_FullName { get; set; }
    public string? Designation { get; set; }
    public string? Emp_Name { get; set; }
    public string? DOB { get; set; }
    public string? Mobile_number { get; set; }
    public string? Address_of_office { get; set; }
    public string? NIN_Number { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? Class_of_official { get; set; }
    public string? Residencial_Address { get; set; }
    public string? Email_Address { get; set; }
    public string? Ddo_code { get; set; }
    public string? Ddo_name { get; set; }
    public string? Ddo_Kgid_no { get; set; }
    public string? Photo { get; set; }
    public string? hash_of_aadhar { get; set; }

    // Static parameters, not mapped to the database
    [NotMapped]
    public int? _ResponseCode { get; set; }

    [NotMapped]
    public string? _responsdisc { get; set; }
}

public class apidis
{
    public int Id { get; set; }
    public string? Device_ID { get; set; }
    public string? KGID { get; set; }
    public string? Department_ID { get; set; }
    public string? Grievance_ID { get; set; }
    public string? Description { get; set; }
    public string? Mobile_Number { get; set; }
    public string? Status { get; set; }

}

public class giv
{
    public int id { get; set; }
    public string? Department_ID { get; set; }
    public string? Grievance_ID { get; set; }
    public string? Grievance_Name { get; set; }
}

public class AadharRequest
{
    public string hash_of_aadhar { get; set; }
}

public class kgidRequest
{
    public string kgid_No { get; set; }
}

