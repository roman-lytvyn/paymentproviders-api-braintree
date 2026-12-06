using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoAccountDetails</c> type.</summary>
public class VenmoAccountDetails
{
	[JsonProperty("username")]
	public string? Username { get; set; }

	[JsonProperty("venmoUserId")]
	public string? VenmoUserId { get; set; }
}
