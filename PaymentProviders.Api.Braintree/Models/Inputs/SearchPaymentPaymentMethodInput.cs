using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentPaymentMethodInput</c> input.</summary>
public class SearchPaymentPaymentMethodInput
{
	[JsonProperty("paymentMethodId")]
	public SearchValueInput? PaymentMethodId { get; set; }

	[JsonProperty("paymentMethodSnapshot")]
	public SearchPaymentPaymentMethodSnapshotInput? PaymentMethodSnapshot { get; set; }
}
