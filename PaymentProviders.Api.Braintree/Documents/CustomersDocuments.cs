namespace PaymentProviders.Api.Braintree.Documents;

internal static class CustomersDocuments
{
	public const string CreateCustomer = "mutation CreateCustomer($input: CreateCustomerInput) { createCustomer(input: $input)";

	public const string CreateCustomerSelection =
		@"clientMutationId
customer {
  id
  legacyId
  company
  createdAt
  customFields {
    name
    value
  }
  defaultPaymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  email
  firstName
  lastName
  phoneNumber
  fax
  website
}";

	public const string UpdateCustomer = "mutation UpdateCustomer($input: UpdateCustomerInput!) { updateCustomer(input: $input)";

	public const string UpdateCustomerSelection =
		@"clientMutationId
customer {
  id
  legacyId
  company
  createdAt
  customFields {
    name
    value
  }
  defaultPaymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  email
  firstName
  lastName
  phoneNumber
  fax
  website
}";

	public const string DeleteCustomer = "mutation DeleteCustomer($input: DeleteCustomerInput!) { deleteCustomer(input: $input)";

	public const string DeleteCustomerSelection =
		@"clientMutationId";

	public const string Customers = "query Customers($input: CustomerSearchInput!, $first: Int, $after: String) { customers(input: $input, first: $first, after: $after)";

	public const string CustomersSelection =
		@"edges {
  cursor
  node {
    id
    legacyId
    company
    createdAt
    customFields {
      name
      value
    }
    defaultPaymentMethod {
      id
      legacyId
      usage
      createdAt
    }
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";
}
