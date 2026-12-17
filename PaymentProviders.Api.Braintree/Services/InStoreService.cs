using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>In-store reader and location operations.</summary>
public partial class InStoreService
{
	private readonly BraintreeTransport _transport;

	internal InStoreService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>pingInStoreReader</c> query.</summary>
	public Task<BraintreeResponse<InStoreReader>> PingReaderAsync(string readerId, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreReader>("pingInStoreReader", InStoreDocuments.PingInStoreReader, InStoreDocuments.PingInStoreReaderSelection, new Dictionary<string, object?> { ["readerId"] = readerId }, requestOptions, cancellationToken);

	/// <summary>The <c>inStoreReaders</c> query.</summary>
	public Task<BraintreeResponse<InStoreReaderConnection>> SearchReadersAsync(InStoreReaderSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreReaderConnection>("inStoreReaders", InStoreDocuments.InStoreReaders, InStoreDocuments.InStoreReadersSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>inStoreLocations</c> query.</summary>
	public Task<BraintreeResponse<InStoreLocationConnection>> ListLocationsAsync(long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreLocationConnection>("inStoreLocations", InStoreDocuments.InStoreLocations, InStoreDocuments.InStoreLocationsSelection, new Dictionary<string, object?> { ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>searchInStoreLocations</c> query.</summary>
	public Task<BraintreeResponse<InStoreLocationSearchConnection>> SearchLocationsAsync(InStoreLocationSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreLocationSearchConnection>("searchInStoreLocations", InStoreDocuments.SearchInStoreLocations, InStoreDocuments.SearchInStoreLocationsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>createInStoreLocation</c> mutation.</summary>
	public Task<BraintreeResponse<CreateInStoreLocationPayload>> CreateInStoreLocationAsync(CreateInStoreLocationInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateInStoreLocationPayload>("createInStoreLocation", InStoreDocuments.CreateInStoreLocation, InStoreDocuments.CreateInStoreLocationSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateInStoreLocation</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateInStoreLocationPayload>> UpdateInStoreLocationAsync(UpdateInStoreLocationInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateInStoreLocationPayload>("updateInStoreLocation", InStoreDocuments.UpdateInStoreLocation, InStoreDocuments.UpdateInStoreLocationSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteInStoreLocation</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteInStoreLocationPayload>> DeleteInStoreLocationAsync(DeleteInStoreLocationInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteInStoreLocationPayload>("deleteInStoreLocation", InStoreDocuments.DeleteInStoreLocation, InStoreDocuments.DeleteInStoreLocationSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>pairInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreReaderPayload>> PairInStoreReaderAsync(PairInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreReaderPayload>("pairInStoreReader", InStoreDocuments.PairInStoreReader, InStoreDocuments.PairInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreReaderPayload>> UpdateInStoreReaderAsync(UpdateInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreReaderPayload>("updateInStoreReader", InStoreDocuments.UpdateInStoreReader, InStoreDocuments.UpdateInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestChargeFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestChargeFromInStoreReaderAsync(RequestChargeFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestChargeFromInStoreReader", InStoreDocuments.RequestChargeFromInStoreReader, InStoreDocuments.RequestChargeFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestAuthorizeFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestAuthorizeFromInStoreReaderAsync(RequestAuthorizeFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestAuthorizeFromInStoreReader", InStoreDocuments.RequestAuthorizeFromInStoreReader, InStoreDocuments.RequestAuthorizeFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestCancelFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestCancelFromInStoreReaderAsync(RequestCancelFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestCancelFromInStoreReader", InStoreDocuments.RequestCancelFromInStoreReader, InStoreDocuments.RequestCancelFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestRefundFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestRefundFromInStoreReaderAsync(RequestRefundFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestRefundFromInStoreReader", InStoreDocuments.RequestRefundFromInStoreReader, InStoreDocuments.RequestRefundFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestVaultFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestVaultFromInStoreReaderAsync(RequestVaultFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestVaultFromInStoreReader", InStoreDocuments.RequestVaultFromInStoreReader, InStoreDocuments.RequestVaultFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestTextDisplayFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestTextDisplayFromInStoreReaderAsync(RequestTextDisplayFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestTextDisplayFromInStoreReader", InStoreDocuments.RequestTextDisplayFromInStoreReader, InStoreDocuments.RequestTextDisplayFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestItemDisplayFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestItemDisplayFromInStoreReaderAsync(RequestItemDisplayFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestItemDisplayFromInStoreReader", InStoreDocuments.RequestItemDisplayFromInStoreReader, InStoreDocuments.RequestItemDisplayFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestFirmwareUpdateFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestFirmwareUpdateFromInStoreReaderAsync(RequestFirmwareUpdateFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestFirmwareUpdateFromInStoreReader", InStoreDocuments.RequestFirmwareUpdateFromInStoreReader, InStoreDocuments.RequestFirmwareUpdateFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestSignaturePromptFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestSignaturePromptFromInStoreReaderAsync(RequestSignaturePromptFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestSignaturePromptFromInStoreReader", InStoreDocuments.RequestSignaturePromptFromInStoreReader, InStoreDocuments.RequestSignaturePromptFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestConfirmationPromptFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestConfirmationPromptFromInStoreReaderAsync(RequestConfirmationPromptFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestConfirmationPromptFromInStoreReader", InStoreDocuments.RequestConfirmationPromptFromInStoreReader, InStoreDocuments.RequestConfirmationPromptFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestNonPciCardDataFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestNonPciCardDataFromInStoreReaderAsync(RequestNonPciCardDataFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestNonPciCardDataFromInStoreReader", InStoreDocuments.RequestNonPciCardDataFromInStoreReader, InStoreDocuments.RequestNonPciCardDataFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestAmountPromptFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestAmountPromptFromInStoreReaderAsync(RequestAmountPromptFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestAmountPromptFromInStoreReader", InStoreDocuments.RequestAmountPromptFromInStoreReader, InStoreDocuments.RequestAmountPromptFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestMultiChoiceSingleSelectPromptFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestMultiChoiceSingleSelectPromptFromInStoreReaderAsync(RequestMultiChoiceSingleSelectPromptFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestMultiChoiceSingleSelectPromptFromInStoreReader", InStoreDocuments.RequestMultiChoiceSingleSelectPromptFromInStoreReader, InStoreDocuments.RequestMultiChoiceSingleSelectPromptFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestTextPromptFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestTextPromptFromInStoreReaderAsync(RequestTextPromptFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestTextPromptFromInStoreReader", InStoreDocuments.RequestTextPromptFromInStoreReader, InStoreDocuments.RequestTextPromptFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>requestPrintFromInStoreReader</c> mutation.</summary>
	public Task<BraintreeResponse<InStoreContextPayload>> RequestPrintFromInStoreReaderAsync(RequestPrintFromInStoreReaderInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<InStoreContextPayload>("requestPrintFromInStoreReader", InStoreDocuments.RequestPrintFromInStoreReader, InStoreDocuments.RequestPrintFromInStoreReaderSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
