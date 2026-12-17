using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCustomFieldsInput</c> input.</summary>
public class UpdateCustomFieldsInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }
}
