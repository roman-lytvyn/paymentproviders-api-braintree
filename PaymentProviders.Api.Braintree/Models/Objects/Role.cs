using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Role</c> type.</summary>
public class Role
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("isAccountAdmin")]
	public bool? IsAccountAdmin { get; set; }

	[JsonProperty("rights")]
	public List<Right>? Rights { get; set; }
}
