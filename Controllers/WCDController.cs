using Kamsproject.Model;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Net;
using System.Threading.Tasks;

namespace Kamsproject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WCDController : ControllerBase
    {
        [HttpPost("Take_Home_Ration_API")]
        public async Task<IActionResult> Take_Home_Ration([FromBody] TakeHomeRationAPI reqDTO)
        {
            try
            {
                var client = new RestClient("https://apisetu.gov.in/pt/29/srv/v1/thr");
                var request = new RestRequest("", Method.Post);

                // Add headers
                request.AddHeader("X-APISETU-APIKEY", "kdqtbwMRWFqAT9cspVnKTFQ7mwWkX5o3");
                request.AddHeader("X-APISETU-CLIENTID", "in.gov.karnatakaceg");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "Path=/");

                // Add body
                var body = new
                {
                    project_id = reqDTO.project_id,
                    month = reqDTO.month,
                    year = reqDTO.year
                };
                request.AddJsonBody(body);

                // Execute the request asynchronously
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful)
                {
                    return Ok(response.Content); // Return the successful response
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error: {response.ErrorMessage ?? "Request failed"}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    



    [HttpPost("Hot_Cooked_Meal_API")]
    public async Task<IActionResult> Hot_Cooked_Meal([FromBody] HotCookedMeal reqDTO)
    {
        try
        {
            var client = new RestClient("https://apisetu.gov.in/pt/29/srv/v1/hcm");
            var request = new RestRequest("", Method.Post);

            // Add headers
            request.AddHeader("X-APISETU-APIKEY", "kdqtbwMRWFqAT9cspVnKTFQ7mwWkX5o3");
            request.AddHeader("X-APISETU-CLIENTID", "in.gov.karnatakaceg");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "Path=/");

            // Add body
            var body = new
            {
                project_id = reqDTO.project_id,
                month = reqDTO.month,
                year = reqDTO.year
            };
            request.AddJsonBody(body);

            // Execute the request asynchronously
            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful)
            {
                return Ok(response.Content); // Return the successful response
            }
            else
            {
                return StatusCode((int)response.StatusCode, $"Error: {response.ErrorMessage ?? "Request failed"}");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

        [HttpPost("Growth_Monitoring_API")]
        public async Task<IActionResult> Growth_Monitoring([FromBody] Growth_Monitoring reqDTO)
        {
            try
            {
                var client = new RestClient("https://apisetu.gov.in/pt/29/srv/v1/gm");
                var request = new RestRequest("", Method.Post);

                // Add headers
                request.AddHeader("X-APISETU-APIKEY", "kdqtbwMRWFqAT9cspVnKTFQ7mwWkX5o3");
                request.AddHeader("X-APISETU-CLIENTID", "in.gov.karnatakaceg");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "Path=/");

                // Add body
                var body = new
                {
                    project_id = reqDTO.project_id,
                    month = reqDTO.month,
                    year = reqDTO.year
                };
                request.AddJsonBody(body);

                // Execute the request asynchronously
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful)
                {
                    return Ok(response.Content); // Return the successful response
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error: {response.ErrorMessage ?? "Request failed"}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPost("Pregnant_Women_Listing_API")]
        public async Task<IActionResult> Pregnant_Women_Listing([FromBody] Pregnant_Women_Listing reqDTO)
        {
            try
            {
                var client = new RestClient("https://apisetu.gov.in/pt/29/srv/v1/pregnant_women");
                var request = new RestRequest("", Method.Post);

                // Add headers
                request.AddHeader("X-APISETU-APIKEY", "kdqtbwMRWFqAT9cspVnKTFQ7mwWkX5o3");
                request.AddHeader("X-APISETU-CLIENTID", "in.gov.karnatakaceg");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "Path=/");

                // Add body
                var body = new
                {
                    project_id = reqDTO.project_id,
                    date = reqDTO.date,
                    month = reqDTO.month,
                    year = reqDTO.year
                };
                request.AddJsonBody(body);

                // Execute the request asynchronously
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful)
                {
                    return Ok(response.Content); // Return the successful response
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error: {response.ErrorMessage ?? "Request failed"}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPost("Lactating_Mothers_Listing_API")]
        public async Task<IActionResult> Lactating_Mothers_Listing([FromBody] Lactating_Mothers_Listing reqDTO)
        {
            try
            {
                var client = new RestClient("https://apisetu.gov.in/pt/29/srv/v1/lactating_mother");
                var request = new RestRequest("", Method.Post);

                // Add headers
                request.AddHeader("X-APISETU-APIKEY", "kdqtbwMRWFqAT9cspVnKTFQ7mwWkX5o3");
                request.AddHeader("X-APISETU-CLIENTID", "in.gov.karnatakaceg");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "Path=/");

                // Add body
                var body = new
                {
                    project_id = reqDTO.project_id,
                    date = reqDTO.date,
                    month = reqDTO.month,
                    year = reqDTO.year
                };
                request.AddJsonBody(body);

                // Execute the request asynchronously
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful)
                {
                    return Ok(response.Content); // Return the successful response
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error: {response.ErrorMessage ?? "Request failed"}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }




    }
}
