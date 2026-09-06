using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Didyar.WebAPI.Utils;

public static class TokenManager
{
	public static string GenerateJwtToken(List<Claim> authClaims, IConfiguration _configuration)
	{
		var tokenValidityInMinutes = Convert.ToDouble(_configuration["JWT:TokenValidityInMinutes"]);

		var secretKey = Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]); // longer that 16 character
		var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature);

		var encryptionkey = Encoding.UTF8.GetBytes(_configuration["JWT:EncryptKey"]); //must be 16 character
		var encryptingCredentials = new EncryptingCredentials(new SymmetricSecurityKey(encryptionkey), SecurityAlgorithms.Aes128KW, SecurityAlgorithms.Aes128CbcHmacSha256);

		var descriptor = new SecurityTokenDescriptor
		{
			Issuer = _configuration["JWT:ValidIssuer"],
			Audience = _configuration["JWT:ValidAudience"],
			IssuedAt = DateTime.Now,
			NotBefore = DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JWT:NotBeforeMinutes"])),
			Expires = DateTime.Now.AddMinutes(tokenValidityInMinutes),
			SigningCredentials = signingCredentials,
			EncryptingCredentials = encryptingCredentials,
			Subject = new ClaimsIdentity(authClaims)
		};

		JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
		JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
		JwtSecurityTokenHandler.DefaultOutboundClaimTypeMap.Clear();

		var tokenHandler = new JwtSecurityTokenHandler();
		var securityToken = tokenHandler.CreateToken(descriptor);
		var jwt = tokenHandler.WriteToken(securityToken);

		return jwt;
	}

	public static string GenerateRefreshToken()
	{
		var randomNumber = new byte[64];
		using var rng = RandomNumberGenerator.Create();
		rng.GetBytes(randomNumber);
		return Convert.ToBase64String(randomNumber);
	}

	public static ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token, IConfiguration _configuration)
	{
		try
		{
			var secretKey = Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]);
			var encryptionKey = Encoding.UTF8.GetBytes(_configuration["JWT:EncryptKey"]);

			var tokenValidationParameters = new TokenValidationParameters
			{
				ClockSkew = TimeSpan.Zero, // default: 5 min
				RequireSignedTokens = true,
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(secretKey),
				RequireExpirationTime = true,
				ValidateLifetime = false,
				ValidateAudience = true, //default : false
				ValidAudience = _configuration["JWT:ValidAudience"],
				ValidateIssuer = true, //default : false
				ValidIssuer = _configuration["JWT:ValidIssuer"],
				TokenDecryptionKey = new SymmetricSecurityKey(encryptionKey)
			};

			var tokenHandler = new JwtSecurityTokenHandler();
			SecurityToken securityToken;
			var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);
			var jwtSecurityToken = securityToken as JwtSecurityToken;

			return principal;
		}
		catch
		{
			return null;
		}

	}

	public static long GetTokenExpirationTime(string token)
	{
		var handler = new JwtSecurityTokenHandler();
		var jwtSecurityToken = handler.ReadJwtToken(token);
		var tokenExp = jwtSecurityToken.Claims.First(claim => claim.Type.Equals("exp")).Value;
		var ticks = long.Parse(tokenExp);
		return ticks;
	}

	public static bool CheckTokenIsValid(string token, IConfiguration _configuration)
	{
		var secretKey = Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]);
		var encryptionKey = Encoding.UTF8.GetBytes(_configuration["JWT:EncryptKey"]);

		var validationParameters = new TokenValidationParameters()
		{
			ClockSkew = TimeSpan.Zero, // default: 5 min
			RequireSignedTokens = true,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(secretKey),
			RequireExpirationTime = true,
			ValidateLifetime = true,
			ValidateAudience = true, //default : false
			ValidAudience = _configuration["JWT:ValidAudience"],
			ValidateIssuer = true, //default : false
			ValidIssuer = _configuration["JWT:ValidIssuer"],
			TokenDecryptionKey = new SymmetricSecurityKey(encryptionKey)
		};

		var tokenHandler = new JwtSecurityTokenHandler();
		SecurityToken validatedToken = null;
		try
		{
			tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
		}
		catch (SecurityTokenException)
		{
			return false;
		}
		catch (Exception e)
		{
			return false;
		}
		//... manual validations return false if anything untoward is discovered
		return validatedToken != null;
	}
}
