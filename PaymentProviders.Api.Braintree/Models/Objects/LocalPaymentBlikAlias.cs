using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LocalPaymentBlikAlias</c> type.</summary>
public class LocalPaymentBlikAlias
{
	[JsonProperty("key")]
	public string? Key { get; set; }

	[JsonProperty("label")]
	public string? Label { get; set; }
}
