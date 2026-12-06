using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationConditionInput</c> input.</summary>
public class InStoreLocationConditionInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("name")]
	public SearchTextValueInput? Name { get; set; }

	[JsonProperty("internalName")]
	public SearchTextValueInput? InternalName { get; set; }

	[JsonProperty("address")]
	public InStoreLocationAddressSearchInput? Address { get; set; }
}
