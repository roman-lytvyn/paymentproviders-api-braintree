using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IdsFromLegacyIdsInput</c> input.</summary>
public class IdsFromLegacyIdsInput
{
	[JsonProperty("ids")]
	public List<LegacyIdElementsInput>? Ids { get; set; }
}
