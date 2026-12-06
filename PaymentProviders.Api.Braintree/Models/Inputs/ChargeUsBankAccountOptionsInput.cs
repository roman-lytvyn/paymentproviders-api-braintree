using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargeUsBankAccountOptionsInput</c> input.</summary>
public class ChargeUsBankAccountOptionsInput
{
	[JsonProperty("standardEntryClassCode")]
	public string? StandardEntryClassCode { get; set; }

	[JsonProperty("achMandate")]
	public string? AchMandate { get; set; }

	[JsonProperty("achMandateAcceptedAt")]
	public string? AchMandateAcceptedAt { get; set; }
}
