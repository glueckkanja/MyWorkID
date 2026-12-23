terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "5.16.0"
    }
    azuread = {
      source  = "hashicorp/azuread"
      version = "3.10.0"
    }
    time = {
      source  = "hashicorp/time"
      version = "0.14.2"
    }
  }
}

provider "azurerm" {
  resource_provider_registrations = "none"
  tenant_id                       = local.tenant_id
  subscription_id                 = local.subscription_id
  features {}
}

provider "azuread" {
  # Configuration options
}
