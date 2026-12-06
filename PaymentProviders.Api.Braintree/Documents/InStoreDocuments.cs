namespace PaymentProviders.Api.Braintree.Documents;

internal static class InStoreDocuments
{
	public const string PingInStoreReader = "query PingInStoreReader($readerId: ID!) { pingInStoreReader(readerId: $readerId)";

	public const string PingInStoreReaderSelection =
		@"id
name
vendor {
  __typename
  ... on VerifoneVendor {
    model
    osVersion
    serialNumber
  }
}
location {
  id
  name
  internalName
  payerId
  qrCodePaymentsEnabled
}
status
pairedAt
lastSeenAt
offlineSince
softwareVersion";

	public const string InStoreReaders = "query InStoreReaders($input: InStoreReaderSearchInput!, $first: Int, $after: String) { inStoreReaders(input: $input, first: $first, after: $after)";

	public const string InStoreReadersSelection =
		@"edges {
  cursor
  node {
    id
    name
    vendor {
      __typename
      ... on VerifoneVendor {
        model
        osVersion
        serialNumber
      }
    }
    location {
      id
      name
      internalName
      payerId
      qrCodePaymentsEnabled
    }
    status
    pairedAt
    lastSeenAt
    offlineSince
    softwareVersion
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string InStoreLocations = "query InStoreLocations($first: Int, $after: String) { inStoreLocations(first: $first, after: $after)";

	public const string InStoreLocationsSelection =
		@"edges {
  cursor
  node {
    id
    name
    internalName
    address {
      streetAddress
      extendedAddress
      locality
      region
      postalCode
      countryCode
    }
    geoCoordinates {
      latitude
      longitude
    }
    payerId
    qrCodePaymentsEnabled
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string SearchInStoreLocations = "query SearchInStoreLocations($input: InStoreLocationSearchInput!, $first: Int, $after: String) { searchInStoreLocations(input: $input, first: $first, after: $after)";

	public const string SearchInStoreLocationsSelection =
		@"edges {
  cursor
  node {
    id
    name
    internalName
    address {
      streetAddress
      extendedAddress
      locality
      region
      postalCode
      countryCode
    }
    geoCoordinates {
      latitude
      longitude
    }
    payerId
    qrCodePaymentsEnabled
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string CreateInStoreLocation = "mutation CreateInStoreLocation($input: CreateInStoreLocationInput!) { createInStoreLocation(input: $input)";

	public const string CreateInStoreLocationSelection =
		@"clientMutationId
location {
  id
  name
  internalName
  address {
    streetAddress
    extendedAddress
    locality
    region
    postalCode
    countryCode
  }
  geoCoordinates {
    latitude
    longitude
  }
  payerId
  qrCodePaymentsEnabled
}";

	public const string UpdateInStoreLocation = "mutation UpdateInStoreLocation($input: UpdateInStoreLocationInput!) { updateInStoreLocation(input: $input)";

	public const string UpdateInStoreLocationSelection =
		@"clientMutationId
location {
  id
  name
  internalName
  address {
    streetAddress
    extendedAddress
    locality
    region
    postalCode
    countryCode
  }
  geoCoordinates {
    latitude
    longitude
  }
  payerId
  qrCodePaymentsEnabled
}";

	public const string DeleteInStoreLocation = "mutation DeleteInStoreLocation($input: DeleteInStoreLocationInput!) { deleteInStoreLocation(input: $input)";

	public const string DeleteInStoreLocationSelection =
		@"clientMutationId";

	public const string PairInStoreReader = "mutation PairInStoreReader($input: PairInStoreReaderInput!) { pairInStoreReader(input: $input)";

	public const string PairInStoreReaderSelection =
		@"clientMutationId
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}";

	public const string UpdateInStoreReader = "mutation UpdateInStoreReader($input: UpdateInStoreReaderInput!) { updateInStoreReader(input: $input)";

	public const string UpdateInStoreReaderSelection =
		@"clientMutationId
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}";

	public const string RequestChargeFromInStoreReader = "mutation RequestChargeFromInStoreReader($input: RequestChargeFromInStoreReaderInput!) { requestChargeFromInStoreReader(input: $input)";

	public const string RequestChargeFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestAuthorizeFromInStoreReader = "mutation RequestAuthorizeFromInStoreReader($input: RequestAuthorizeFromInStoreReaderInput!) { requestAuthorizeFromInStoreReader(input: $input)";

	public const string RequestAuthorizeFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestCancelFromInStoreReader = "mutation RequestCancelFromInStoreReader($input: RequestCancelFromInStoreReaderInput!) { requestCancelFromInStoreReader(input: $input)";

	public const string RequestCancelFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestRefundFromInStoreReader = "mutation RequestRefundFromInStoreReader($input: RequestRefundFromInStoreReaderInput!) { requestRefundFromInStoreReader(input: $input)";

	public const string RequestRefundFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestVaultFromInStoreReader = "mutation RequestVaultFromInStoreReader($input: RequestVaultFromInStoreReaderInput!) { requestVaultFromInStoreReader(input: $input)";

	public const string RequestVaultFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestTextDisplayFromInStoreReader = "mutation RequestTextDisplayFromInStoreReader($input: RequestTextDisplayFromInStoreReaderInput!) { requestTextDisplayFromInStoreReader(input: $input)";

	public const string RequestTextDisplayFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestItemDisplayFromInStoreReader = "mutation RequestItemDisplayFromInStoreReader($input: RequestItemDisplayFromInStoreReaderInput!) { requestItemDisplayFromInStoreReader(input: $input)";

	public const string RequestItemDisplayFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestFirmwareUpdateFromInStoreReader = "mutation RequestFirmwareUpdateFromInStoreReader($input: RequestFirmwareUpdateFromInStoreReaderInput!) { requestFirmwareUpdateFromInStoreReader(input: $input)";

	public const string RequestFirmwareUpdateFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestSignaturePromptFromInStoreReader = "mutation RequestSignaturePromptFromInStoreReader($input: RequestSignaturePromptFromInStoreReaderInput!) { requestSignaturePromptFromInStoreReader(input: $input)";

	public const string RequestSignaturePromptFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestConfirmationPromptFromInStoreReader = "mutation RequestConfirmationPromptFromInStoreReader($input: RequestConfirmationPromptFromInStoreReaderInput!) { requestConfirmationPromptFromInStoreReader(input: $input)";

	public const string RequestConfirmationPromptFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestNonPciCardDataFromInStoreReader = "mutation RequestNonPciCardDataFromInStoreReader($input: RequestNonPciCardDataFromInStoreReaderInput!) { requestNonPciCardDataFromInStoreReader(input: $input)";

	public const string RequestNonPciCardDataFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestAmountPromptFromInStoreReader = "mutation RequestAmountPromptFromInStoreReader($input: RequestAmountPromptFromInStoreReaderInput!) { requestAmountPromptFromInStoreReader(input: $input)";

	public const string RequestAmountPromptFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestMultiChoiceSingleSelectPromptFromInStoreReader = "mutation RequestMultiChoiceSingleSelectPromptFromInStoreReader($input: RequestMultiChoiceSingleSelectPromptFromInStoreReaderInput!) { requestMultiChoiceSingleSelectPromptFromInStoreReader(input: $input)";

	public const string RequestMultiChoiceSingleSelectPromptFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestTextPromptFromInStoreReader = "mutation RequestTextPromptFromInStoreReader($input: RequestTextPromptFromInStoreReaderInput!) { requestTextPromptFromInStoreReader(input: $input)";

	public const string RequestTextPromptFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";

	public const string RequestPrintFromInStoreReader = "mutation RequestPrintFromInStoreReader($input: RequestPrintFromInStoreReaderInput!) { requestPrintFromInStoreReader(input: $input)";

	public const string RequestPrintFromInStoreReaderSelection =
		@"clientMutationId
id
reader {
  id
  name
  vendor {
    __typename
    ... on VerifoneVendor {
      model
      osVersion
      serialNumber
    }
  }
  location {
    id
    name
    internalName
    payerId
    qrCodePaymentsEnabled
  }
  status
  pairedAt
  lastSeenAt
  offlineSince
  softwareVersion
}
status";
}
