using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteOAuthClientSecretPayload</c> type.</summary>
public class DeleteOAuthClientSecretPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
