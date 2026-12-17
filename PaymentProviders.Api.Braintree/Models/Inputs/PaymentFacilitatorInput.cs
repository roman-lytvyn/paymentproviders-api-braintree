using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentFacilitatorInput</c> input.</summary>
public class PaymentFacilitatorInput
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("subMerchantDetails")]
	public SubMerchantDetailsInput? SubMerchantDetails { get; set; }
}
