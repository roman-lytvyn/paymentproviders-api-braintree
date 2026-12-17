using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderSearchInput</c> input.</summary>
public class InStoreReaderSearchInput
{
	[JsonProperty("conditionsIn")]
	public List<InStoreReaderConditionInput>? ConditionsIn { get; set; }
}
