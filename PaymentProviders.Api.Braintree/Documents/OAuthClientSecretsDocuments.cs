namespace PaymentProviders.Api.Braintree.Documents;

internal static class OAuthClientSecretsDocuments
{
	public const string CreateOAuthClientSecret = "mutation CreateOAuthClientSecret($input: CreateOAuthClientSecretInput!) { createOAuthClientSecret(input: $input)";

	public const string CreateOAuthClientSecretSelection =
		@"clientMutationId
secret";

	public const string DisableOAuthClientSecret = "mutation DisableOAuthClientSecret($input: DisableOAuthClientSecretInput!) { disableOAuthClientSecret(input: $input)";

	public const string DisableOAuthClientSecretSelection =
		@"clientMutationId
oauthClientSecret {
  maskedSecret
  disabled
}";

	public const string DeleteOAuthClientSecret = "mutation DeleteOAuthClientSecret($input: DeleteOAuthClientSecretInput!) { deleteOAuthClientSecret(input: $input)";

	public const string DeleteOAuthClientSecretSelection =
		@"clientMutationId";
}
