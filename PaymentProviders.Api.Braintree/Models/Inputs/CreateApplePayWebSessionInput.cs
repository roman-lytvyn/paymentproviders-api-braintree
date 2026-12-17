using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateApplePayWebSessionInput</c> input.</summary>
public class CreateApplePayWebSessionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("domainName")]
	public string? DomainName { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("validationUrl")]
	public string? ValidationUrl { get; set; }
}
