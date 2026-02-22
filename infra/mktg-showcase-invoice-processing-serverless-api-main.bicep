
@description('Location to deploy the resources')
param location string = resourceGroup().location

@description('Prefix for the environment name when creating the resources in this deployment.')
param environmentNamePrefix string

@description('Prefix for the name of the application, workload, or service that the resource is a part of.')
param ProjectOrApplicationNamePrefix string = 'showcase'

@description('Prefix for the name of the application instance.')
param ProjectOrApplicationInstanceNamePrefix string = '01'

@description('The object ID of the user or service principal that will be granted access to the key vault.')
param KeyVaultAdministratorObjectId string = '0a72ef1e-b810-44f0-81bb-1cce3951949e'

@description('Runtime for the function worker.')
@allowed([
  'dotnet'
  'node'
  'python'
  'java'
  'dotnet-isolated'
])
param functionWorkerRuntime string 

@description('Name of the function app.')
param FunctionAppName string

@description('Specifies the operating system used for the Azure Function hosting plan.')
@allowed([
  'Windows'
  'Linux'
])
param functionPlanOS string


var applicationRegionPrefix = substring(location, 0, 2)

var resourceNameSuffix = '${environmentNamePrefix}-${applicationRegionPrefix}-${ProjectOrApplicationInstanceNamePrefix}'

var hostingPlanName = 'asp-${ProjectOrApplicationNamePrefix}-${resourceNameSuffix}'

var storageAccountNamePrefix = 'st-${ProjectOrApplicationNamePrefix}-${resourceNameSuffix}'

var storageAccountFullName = toLower(replace(storageAccountNamePrefix, '-', ''))

var storageAccountName = length(storageAccountFullName) > 23 ? substring(storageAccountFullName,0,23) : storageAccountFullName

var isReserved = ((functionPlanOS == 'Linux') ? true : false)

var functionAppkind = (isReserved ? 'functionapp,linux' : 'functionapp')


var functionAppName = 'func-${ProjectOrApplicationNamePrefix}-${FunctionAppName}-${resourceNameSuffix}'

var singleSQLDatabaseName ='sqldb-${ProjectOrApplicationNamePrefix}-${FunctionAppName}-${resourceNameSuffix}'

var singleSQLDatabaseServerName ='sql-${ProjectOrApplicationNamePrefix}-${FunctionAppName}-${resourceNameSuffix}'

var keyVaultName = 'kv-${ProjectOrApplicationNamePrefix}-vault-${resourceNameSuffix}'

var keyVaultResopurceName = length(keyVaultName) > 24 ? substring(keyVaultName,0,24) : keyVaultName


module keyVault './templates/key-vault.bicep'={
  name:keyVaultResopurceName
  params:{
    keyVaultName:keyVaultResopurceName
    location:location
    skuName:'standard'
    enabledForDeployment:true
    enabledForDiskEncryption:false
    enabledForTemplateDeployment:true
    tenantId:subscription().tenantId
    objectId:KeyVaultAdministratorObjectId 
    roleName:'Key Vault Administrator'
    principalType:'User'
    secretName:'demo-secret-name'
    secretValue:'demo secret value'
  }
}


resource kv 'Microsoft.KeyVault/vaults@2022-07-01' existing = {
  name: keyVaultResopurceName
  scope: resourceGroup(subscription().subscriptionId, resourceGroup().name )
}


module singleSQLDatabase './templates/sql-database-single.bicep' ={
  name:singleSQLDatabaseServerName
  params:{
    serverName:singleSQLDatabaseServerName
    sqlDBName:singleSQLDatabaseName
    location:location
    administratorLogin:kv.getSecret('SqladministratorLoginId')
    administratorLoginPassword:kv.getSecret('SqladministratorLoginPassword')
  }
  dependsOn: [
    keyVault
  ]
}

//var sqlConnectionString = 'Server=tcp:${singleSQLDatabase.outputs.sqlServerName}${singleSQLDatabase.outputs.fullyQualifiedDomainName},1433;Initial Catalog=${singleSQLDatabase.outputs.sqlDBName};Persist Security Info=False;User ID=${administratorLogin};Password=${administratorLoginPassword};MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;}'

module storageAccountResource './templates/storage-account.bicep' ={
  name: storageAccountName
  params: { 
  storageAccountName:storageAccountName
  storageAccountType:'Standard_LRS'
  location:location
  }
}

module containersBlobServices './templates/blob-services.bicep' ={
  name:'containersBlobServices'
  params:{
    storageAccountName:storageAccountName
    storagecontainersNames:[
      'invoice-processing-step1-as-json-data'
      'invoice-processing-step2-as-html-data'
      'invoice-processing-step3-as-pdf-data'
    ]
  }
}


module HostingPlan './templates/hosting-plan.bicep' ={
  name: hostingPlanName
  params: { 
    location:location
    hostingPlanName:hostingPlanName
    isReserved:isReserved
  }
  dependsOn: [
    storageAccountResource
  ]
}

module FunctionAppInvoiceProcessing './templates/function-app.bicep'={
  name: functionAppName
  params: {
    functionAppName:functionAppName
    hostingPlanId:HostingPlan.outputs.hostingPlanId
    storageAccountName:storageAccountResource.name
    functionWorkerRuntime:functionWorkerRuntime
    location:location
    netFrameworkVersion:'8.0'
    linuxFxVersion:'DOTNET-ISOLATED|8.0'
    kind:functionAppkind
    keyVaultName:keyVaultResopurceName
    additionalAppSettings:{
      SqlConnectionString: '@Microsoft.KeyVault(VaultName=${kv.name};SecretName=InvoiceProcessing--ConnectionStrings--SqlConnectionString)'
   }  
   }
   dependsOn: [
    HostingPlan
    storageAccountResource
    singleSQLDatabase
  ]
}









