using System.Net;

namespace Kamsproject.Model
{
    public class TakeHomeRationAPI
    {
        public int project_id { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }

    public class HotCookedMeal
    {
        public int project_id { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }

    public class Growth_Monitoring {
        public int project_id { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }


    public class Pregnant_Women_Listing
    {
        public int project_id { get; set; }
        public int date {  get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }

    public class Lactating_Mothers_Listing
    {
        public int project_id { get; set; }
        public int date { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }

}
