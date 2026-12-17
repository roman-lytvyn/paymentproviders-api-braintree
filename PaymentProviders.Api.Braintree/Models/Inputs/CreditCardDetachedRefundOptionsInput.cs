using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardDetachedRefundOptionsInput</c> input.</summary>
public class CreditCardDetachedRefundOptionsInput
{
	[JsonProperty("merchantCategoryCode")]
	public string? MerchantCategoryCode { get; set; }

	[JsonProperty("surchargeAmount")]
	public string? SurchargeAmount { get; set; }
}
