using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateBillingAgreementJwtPayload</c> type.</summary>
public class CreateBillingAgreementJwtPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("jwt")]
	public string? Jwt { get; set; }
}
