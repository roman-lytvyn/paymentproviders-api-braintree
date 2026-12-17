using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateBillingAgreementJwtInput</c> input.</summary>
public class CreateBillingAgreementJwtInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodJwt")]
	public string? PaymentMethodJwt { get; set; }
}
