using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationSearchInput</c> input.</summary>
public class InStoreLocationSearchInput
{
	[JsonProperty("conditionsIn")]
	public List<InStoreLocationConditionInput>? ConditionsIn { get; set; }
}
