using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalProductAttributesInput</c> input.</summary>
public class PayPalProductAttributesInput
{
	[JsonProperty("paypalBillingAgreementChargePattern")]
	public string? PaypalBillingAgreementChargePattern { get; set; }
}
