param location string = 'eastus'

resource serviceBus 'Microsoft.ServiceBus/namespaces@2022-10-01-preview' = {
  name: 'parcel-servicebus'
  location: location
  sku: {
    name: 'Standard'
    tier: 'Standard'
  }
}

resource cosmos 'Microsoft.DocumentDB/databaseAccounts@2023-03-01-preview' = {
  name: 'parcel-cosmos'
  location: location
  kind: 'GlobalDocumentDB'
  properties: {
    databaseAccountOfferType: 'Standard'
  }
}