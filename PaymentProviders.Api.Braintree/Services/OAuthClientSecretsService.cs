using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>OAuth client secret operations.</summary>
public partial class OAuthClientSecretsService
{
	private readonly BraintreeTransport _transport;

	internal OAuthClientSecretsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>createOAuthClientSecret</c> mutation.</summary>
	public Task<BraintreeResponse<CreateOAuthClientSecretPayload>> CreateOAuthClientSecretAsync(CreateOAuthClientSecretInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateOAuthClientSecretPayload>("createOAuthClientSecret", OAuthClientSecretsDocuments.CreateOAuthClientSecret, OAuthClientSecretsDocuments.CreateOAuthClientSecretSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>disableOAuthClientSecret</c> mutation.</summary>
	public Task<BraintreeResponse<DisableOAuthClientSecretPayload>> DisableOAuthClientSecretAsync(DisableOAuthClientSecretInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DisableOAuthClientSecretPayload>("disableOAuthClientSecret", OAuthClientSecretsDocuments.DisableOAuthClientSecret, OAuthClientSecretsDocuments.DisableOAuthClientSecretSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteOAuthClientSecret</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteOAuthClientSecretPayload>> DeleteOAuthClientSecretAsync(DeleteOAuthClientSecretInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteOAuthClientSecretPayload>("deleteOAuthClientSecret", OAuthClientSecretsDocuments.DeleteOAuthClientSecret, OAuthClientSecretsDocuments.DeleteOAuthClientSecretSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
