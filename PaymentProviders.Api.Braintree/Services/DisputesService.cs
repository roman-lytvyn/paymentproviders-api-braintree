using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Dispute operations.</summary>
public partial class DisputesService
{
	private readonly BraintreeTransport _transport;

	internal DisputesService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>acceptDispute</c> mutation.</summary>
	public Task<BraintreeResponse<AcceptDisputePayload>> AcceptDisputeAsync(AcceptDisputeInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<AcceptDisputePayload>("acceptDispute", DisputesDocuments.AcceptDispute, DisputesDocuments.AcceptDisputeSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>finalizeDispute</c> mutation.</summary>
	public Task<BraintreeResponse<FinalizeDisputePayload>> FinalizeDisputeAsync(FinalizeDisputeInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<FinalizeDisputePayload>("finalizeDispute", DisputesDocuments.FinalizeDispute, DisputesDocuments.FinalizeDisputeSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createDisputeTextEvidence</c> mutation.</summary>
	public Task<BraintreeResponse<CreateDisputeTextEvidencePayload>> CreateDisputeTextEvidenceAsync(CreateDisputeTextEvidenceInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateDisputeTextEvidencePayload>("createDisputeTextEvidence", DisputesDocuments.CreateDisputeTextEvidence, DisputesDocuments.CreateDisputeTextEvidenceSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteDisputeEvidence</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteDisputeEvidencePayload>> DeleteDisputeEvidenceAsync(DeleteDisputeEvidenceInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteDisputeEvidencePayload>("deleteDisputeEvidence", DisputesDocuments.DeleteDisputeEvidence, DisputesDocuments.DeleteDisputeEvidenceSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>submitDisputeFeedback</c> mutation.</summary>
	public Task<BraintreeResponse<SubmitFeedbackPayload>> SubmitDisputeFeedbackAsync(SubmitDisputeFeedbackInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<SubmitFeedbackPayload>("submitDisputeFeedback", DisputesDocuments.SubmitDisputeFeedback, DisputesDocuments.SubmitDisputeFeedbackSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>disputes</c> query.</summary>
	public Task<BraintreeResponse<DisputeConnection>> SearchAsync(DisputeSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DisputeConnection>("disputes", DisputesDocuments.Disputes, DisputesDocuments.DisputesSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);
}
