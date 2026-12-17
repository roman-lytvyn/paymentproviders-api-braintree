using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCustomFieldsPayload</c> type.</summary>
public class UpdateCustomFieldsPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customFields")]
	public List<CustomField>? CustomFields { get; set; }
}
