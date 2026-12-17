using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentSEPADirectDebitDetailsInput</c> input.</summary>
public class SearchPaymentSEPADirectDebitDetailsInput
{
	[JsonProperty("paymentId")]
	public SearchValueInput? PaymentId { get; set; }
}
