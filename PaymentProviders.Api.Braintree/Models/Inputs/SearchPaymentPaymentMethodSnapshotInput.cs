using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentPaymentMethodSnapshotInput</c> input.</summary>
public class SearchPaymentPaymentMethodSnapshotInput
{
	[JsonProperty("type")]
	public SearchPaymentMethodSnapshotTypeInput? Type { get; set; }

	[JsonProperty("creditCardDetails")]
	public SearchPaymentCreditCardDetailsInput? CreditCardDetails { get; set; }

	[JsonProperty("payPalDetails")]
	public SearchPaymentPayPalDetailsInput? PayPalDetails { get; set; }

	[JsonProperty("sepaDirectDebitDetails")]
	public SearchPaymentSEPADirectDebitDetailsInput? SepaDirectDebitDetails { get; set; }
}
