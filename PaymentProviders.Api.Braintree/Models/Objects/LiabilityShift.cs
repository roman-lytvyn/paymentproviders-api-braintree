using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LiabilityShift</c> type.</summary>
public class LiabilityShift
{
	[JsonProperty("responsibleParty")]
	public string? ResponsibleParty { get; set; }

	[JsonProperty("conditions")]
	public List<string>? Conditions { get; set; }
}
