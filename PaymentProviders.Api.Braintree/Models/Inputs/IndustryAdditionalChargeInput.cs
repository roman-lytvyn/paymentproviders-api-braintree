using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IndustryAdditionalChargeInput</c> input.</summary>
public class IndustryAdditionalChargeInput
{
	[JsonProperty("kind")]
	public string? Kind { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }
}
