using System.ComponentModel.DataAnnotations.Schema;

namespace panchayath.Model
{
    public class UserLogin
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class responseotp
    {
        public string message { get; set; }
        public int status { get; set; }
    }

    public class KgidLogin
    {
         public int Id { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? Department_ID { get; set; }
    }

}
