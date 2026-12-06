using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Account operations.</summary>
public partial class AccountService
{
	private readonly BraintreeTransport _transport;

	internal AccountService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>ping</c> query.</summary>
	public Task<BraintreeResponse<string>> PingAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<string>("ping", AccountDocuments.Ping, null, null, requestOptions, cancellationToken);

	/// <summary>The <c>viewer</c> query.</summary>
	public Task<BraintreeResponse<Viewer>> GetViewerAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<Viewer>("viewer", AccountDocuments.Viewer, AccountDocuments.ViewerSelection, null, requestOptions, cancellationToken);

	/// <summary>The <c>clientConfiguration</c> query.</summary>
	public Task<BraintreeResponse<ClientConfiguration>> GetClientConfigurationAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<ClientConfiguration>("clientConfiguration", AccountDocuments.ClientConfiguration, AccountDocuments.ClientConfigurationSelection, null, requestOptions, cancellationToken);

	/// <summary>The <c>idsFromLegacyIds</c> query.</summary>
	public Task<BraintreeResponse<List<string>>> GetIdsFromLegacyIdsAsync(IdsFromLegacyIdsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<List<string>>("idsFromLegacyIds", AccountDocuments.IdsFromLegacyIds, null, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>roles</c> query.</summary>
	public Task<BraintreeResponse<RoleSearchConnection>> SearchRolesAsync(RoleSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RoleSearchConnection>("roles", AccountDocuments.Roles, AccountDocuments.RolesSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>businessAccountCreationRequests</c> query.</summary>
	public Task<BraintreeResponse<BusinessAccountCreationRequestConnection>> SearchBusinessAccountCreationRequestsAsync(BusinessAccountCreationRequestSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<BusinessAccountCreationRequestConnection>("businessAccountCreationRequests", AccountDocuments.BusinessAccountCreationRequests, AccountDocuments.BusinessAccountCreationRequestsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);
}
