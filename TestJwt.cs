using System;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;

class Program
{
    static void Main()
    {
        var token = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxIiwidW5pcXVlX25hbWUiOiJhZG1pbiIsInJvbGUiOiIiLCJuYmYiOjE3ODQwMTE1NzQsImV4cCI6MTc4NDA5Nzk3NCwiaWF0IjoxNzg0MDExNTc0LCJpc3MiOiJodHRwOi8vbG9jYWxob3N0OjUwMDAiLCJhdWQiOiJodHRwOi8vbG9jYWxob3N0OjUwMDAifQ.DRo5ohknHLIjhxK8UesN7en-ibkCB8nlVO4h1OCJDhsx9Ka_IsuhI9NOOXrzs8YqGEvSYqZj-R3eloAv2Bggow";
        var keyStr = "BuilderManagementSystemSuperSecretKey2026_WithExtraCharactersToMakeIt64BytesOrMore";
        
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr)),
            ValidateIssuer = true,
            ValidIssuer = "http://localhost:5000",
            ValidateAudience = true,
            ValidAudience = "http://localhost:5000",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        
        var handler = new JwtSecurityTokenHandler();
        try
        {
            handler.ValidateToken(token, validationParameters, out var validatedToken);
            Console.WriteLine("Token is VALID!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Token validation failed: " + ex.Message);
        }
    }
}
