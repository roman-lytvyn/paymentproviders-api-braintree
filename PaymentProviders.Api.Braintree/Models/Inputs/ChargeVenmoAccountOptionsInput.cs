using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargeVenmoAccountOptionsInput</c> input.</summary>
public class ChargeVenmoAccountOptionsInput
{
	[JsonProperty("profileId")]
	public string? ProfileId { get; set; }
}
