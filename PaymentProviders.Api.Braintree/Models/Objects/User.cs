using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>User</c> type.</summary>
public class User
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("roles")]
	public List<Role>? Roles { get; set; }
}
