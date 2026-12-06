using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionIndustryInput</c> input.</summary>
public class TransactionIndustryInput
{
	[JsonProperty("lodging")]
	public IndustryLodgingInput? Lodging { get; set; }

	[JsonProperty("cruise")]
	public IndustryCruiseInput? Cruise { get; set; }

	[JsonProperty("flight")]
	public IndustryFlightInput? Flight { get; set; }
}
