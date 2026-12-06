using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountBusinessOwnerInput</c> input.</summary>
public class UsBankAccountBusinessOwnerInput
{
	[JsonProperty("businessName")]
	public string? BusinessName { get; set; }
}
