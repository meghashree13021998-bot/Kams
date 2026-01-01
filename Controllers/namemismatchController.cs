using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace panchayath.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class namemismatchController : ControllerBase
    {
        // Make LevenshteinDistance static
        public static int LevenshteinDistance(string str1, string str2)
        {
            int[,] dp = new int[str1.Length + 1, str2.Length + 1];

            for (int i = 0; i <= str1.Length; i++)
            {
                for (int j = 0; j <= str2.Length; j++)
                {
                    if (i == 0) dp[i, j] = j;
                    else if (j == 0) dp[i, j] = i;
                    else
                    {
                        dp[i, j] = Math.Min(
                            Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1),
                            dp[i - 1, j - 1] + (str1[i - 1] == str2[j - 1] ? 0 : 1)
                        );
                    }
                }
            }

            return dp[str1.Length, str2.Length];
        }

        // Update to return IActionResult
        [HttpPost("name_mismatch")]
        public IActionResult CompareNames([FromBody] NameComparisonRequest request)
        {
            if (string.IsNullOrEmpty(request.Str1) || string.IsNullOrEmpty(request.Str2))
            {
                return BadRequest("Both names must be provided.");
            }

            int distance = LevenshteinDistance(request.Str1, request.Str2);
            double similarityPercentage = (1.0 - (double)distance / Math.Max(request.Str1.Length, request.Str2.Length)) * 100;

            return Ok(new { similarityPercentage });
        }
    }

    // Define a model for the input
    public class NameComparisonRequest
    {
        public string Str1 { get; set; }
        public string Str2 { get; set; }
    }
}
