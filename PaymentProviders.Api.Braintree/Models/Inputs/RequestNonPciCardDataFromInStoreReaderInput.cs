using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestNonPciCardDataFromInStoreReaderInput</c> input.</summary>
public class RequestNonPciCardDataFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("title")]
	public string? Title { get; set; }

	[JsonProperty("textAreaOne")]
	public string? TextAreaOne { get; set; }

	[JsonProperty("textAreaTwo")]
	public string? TextAreaTwo { get; set; }

	[JsonProperty("waitForNextRequest")]
	public bool? WaitForNextRequest { get; set; }

	[JsonProperty("displayTimeout")]
	public long? DisplayTimeout { get; set; }
}
