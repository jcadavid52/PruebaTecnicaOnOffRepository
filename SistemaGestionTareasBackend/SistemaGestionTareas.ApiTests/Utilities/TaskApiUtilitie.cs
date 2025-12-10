using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaGestionTareas.ApplicationCore.Abstractions.Interfaces;
using SistemaGestionTareas.ApplicationCore.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace SistemaGestionTareas.ApiTests.Utilities
{
   
    public class TaskApiUtilitie
    {
        public static void GenerateAutorization(HttpClient client)
        {
            string token = GenerateJwtToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private static string GenerateJwtToken()
        {
            string secretKey = "6t0AW2jhNuQYlWb906A9NXixaIA4Rxtyjfjjk45477fddddd457ff75d4f4f4ccd4df77df";
            string issuer = "https://localhost";
            string audience = "https://localhost";

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, "cc19164b-efcf-4d43-aebt-d2ab6430caaa"),
                new(ClaimTypes.Email, "correotests@gmail.com"),
                new(ClaimTypes.Name, "Usuario Test"),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddDays(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
