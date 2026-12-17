using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AuthorizeVenmoAccountOptionsInput</c> input.</summary>
public class AuthorizeVenmoAccountOptionsInput
{
	[JsonProperty("profileId")]
	public string? ProfileId { get; set; }
}
