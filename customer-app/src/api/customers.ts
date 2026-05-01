import useSWR from "swr";
import { apiRequest } from "./http";

export type CustomerDetails = {
  firstName: string;
  lastName: string;
  fullNameReversed: string;
  fullName: string;
  customerId: string;
  mobileNumber: string;
  email: string;
};

export type NewCustomerRequest = {
  firstName: string;
  lastName: string;
  email?: string;
  mobileNumber?: string;
};

export type NewCustomerResponse = {
  firstName: string;
  lastName: string;
  fullName: string;
  email?: string;
  mobileNumber?: string;
};

export type EditCustomerRequest = Partial<NewCustomerRequest>;

export function getCustomers() {
  return apiRequest<CustomerDetails[]>("/customers");
}

export function useCustomers() {
  return useSWR<CustomerDetails[]>("/customers", getCustomers);
}

export function createCustomer(request: NewCustomerRequest) {
  return apiRequest<NewCustomerResponse>("/customers", {
    method: "POST",
    body: request,
  });
}

export function updateCustomer(customerId: string, request: EditCustomerRequest) {
  return apiRequest<CustomerDetails>(`/customers/${customerId}`, {
    method: "PUT",
    body: request,
  });
}
