import useSWR from "swr";
import { apiRequest } from "./http";

export type OnboardingEvent = {
  onboardingEventId: number;
  eventName: string;
  description?: string;
  eventDate: string;
  createdAt: string;
};

export type OnboardingEventRequest = {
  eventName: string;
  description?: string;
  eventDate: string;
};

export function getOnboardingEvents() {
  return apiRequest<OnboardingEvent[]>("/onboarding-events");
}

export function useOnboardingEvents() {
  return useSWR<OnboardingEvent[]>("/onboarding-events", getOnboardingEvents);
}

export function createOnboardingEvent(request: OnboardingEventRequest) {
  return apiRequest<OnboardingEvent>("/onboarding-events", {
    method: "POST",
    body: request,
  });
}

export function updateOnboardingEvent(eventId: number, request: OnboardingEventRequest) {
  return apiRequest<OnboardingEvent>(`/onboarding-events/${eventId}`, {
    method: "PUT",
    body: request,
  });
}

export function deleteOnboardingEvent(eventId: number) {
  return apiRequest<void>(`/onboarding-events/${eventId}`, {
    method: "DELETE",
  });
}
