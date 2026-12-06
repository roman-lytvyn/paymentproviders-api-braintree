using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeProcessorResponse</c> type.</summary>
public class DisputeProcessorResponse
{
	[JsonProperty("processorComments")]
	public string? ProcessorComments { get; set; }

	[JsonProperty("reason")]
	public string? Reason { get; set; }

	[JsonProperty("reasonCode")]
	public string? ReasonCode { get; set; }

	[JsonProperty("reasonDescription")]
	public string? ReasonDescription { get; set; }

	[JsonProperty("receivedDate")]
	public string? ReceivedDate { get; set; }

	[JsonProperty("referenceNumber")]
	public string? ReferenceNumber { get; set; }
}
