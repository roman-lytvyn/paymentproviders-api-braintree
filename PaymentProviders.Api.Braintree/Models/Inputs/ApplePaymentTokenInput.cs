using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ApplePaymentTokenInput</c> input.</summary>
public class ApplePaymentTokenInput
{
	[JsonProperty("paymentData")]
	public string? PaymentData { get; set; }

	[JsonProperty("paymentInstrumentName")]
	public string? PaymentInstrumentName { get; set; }

	[JsonProperty("paymentNetwork")]
	public string? PaymentNetwork { get; set; }

	[JsonProperty("transactionIdentifier")]
	public string? TransactionIdentifier { get; set; }
}
