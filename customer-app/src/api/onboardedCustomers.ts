import useSWR from "swr";
import { apiRequest } from "./http";

export type OnboardedCustomer = {
  onboardedCustomerId: string;
  customerId: string;
  onboardingEventId: number;
  customerFullName: string;
  eventName: string;
  status: string;
  customerHasSigned: boolean;
  createdDate: string;
};

export type OnboardCustomerRequest = {
  customerId: string;
  onboardingEventId: number;
  customerSignature?: string;
};

export type CustomerSignatureResponse = {
  onboardedCustomerId: string;
  customerSignature: string;
  customerHasSigned: boolean;
};

export function getOnboardedCustomers() {
  return apiRequest<OnboardedCustomer[]>("/onboarded-customers");
}

export function useOnboardedCustomers() {
  return useSWR<OnboardedCustomer[]>("/onboarded-customers", getOnboardedCustomers);
}

export function onboardCustomer(request: OnboardCustomerRequest) {
  return apiRequest<OnboardedCustomer>("/onboarded-customers", {
    method: "POST",
    body: request,
  });
}

export function deleteOnboardedCustomer(onboardedCustomerId: string) {
  return apiRequest<void>(`/onboarded-customers/${onboardedCustomerId}`, {
    method: "DELETE",
  });
}

export function uploadCustomerSignature(onboardedCustomerId: string, signatureImage: Blob) {
  const formData = new FormData();
  formData.append("signatureImage", signatureImage, "signature.png");

  return apiRequest<CustomerSignatureResponse>(
    `/onboarded-customers/${onboardedCustomerId}/signature`,
    {
      method: "POST",
      body: formData,
    },
  );
}
