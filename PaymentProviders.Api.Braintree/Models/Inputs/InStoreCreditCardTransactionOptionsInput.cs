using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreCreditCardTransactionOptionsInput</c> input.</summary>
public class InStoreCreditCardTransactionOptionsInput
{
	[JsonProperty("paymentInitiatedAt")]
	public string? PaymentInitiatedAt { get; set; }
}
