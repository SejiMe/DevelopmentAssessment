import { ClipboardCheck } from "lucide-react";
import { type FormEvent, useState } from "react";
import type { CustomerDetails } from "../../api/customers";
import type { OnboardCustomerRequest } from "../../api/onboardedCustomers";
import type { OnboardingEvent } from "../../api/onboardingEvents";
import { Button } from "../../components/ui/button";
import { Label } from "../../components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../components/ui/select";

type OnboardCustomerFormProps = {
  customers: CustomerDetails[];
  events: OnboardingEvent[];
  onSubmit: (request: OnboardCustomerRequest) => Promise<void>;
};

export function OnboardCustomerForm({ customers, events, onSubmit }: OnboardCustomerFormProps) {
  const [customerId, setCustomerId] = useState("");
  const [onboardingEventId, setOnboardingEventId] = useState("");
  const [saving, setSaving] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSaving(true);

    try {
      await onSubmit({
        customerId,
        onboardingEventId: Number(onboardingEventId),
      });
      setCustomerId("");
      setOnboardingEventId("");
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="grid gap-4 p-5 md:grid-cols-[1fr_1fr_auto]" onSubmit={handleSubmit}>
      <div className="space-y-2">
        <Label>Customer</Label>
        <Select value={customerId} onValueChange={setCustomerId}>
          <SelectTrigger className="h-10 w-full">
            <SelectValue placeholder="Select customer" />
          </SelectTrigger>
          <SelectContent>
          {customers.map((customer) => (
            <SelectItem key={customer.customerId} value={customer.customerId}>
              {customer.fullName}
            </SelectItem>
          ))}
          </SelectContent>
        </Select>
      </div>
      <div className="space-y-2">
        <Label>Event</Label>
        <Select value={onboardingEventId} onValueChange={setOnboardingEventId}>
          <SelectTrigger className="h-10 w-full">
            <SelectValue placeholder="Select event" />
          </SelectTrigger>
          <SelectContent>
          {events.map((event) => (
            <SelectItem key={event.onboardingEventId} value={String(event.onboardingEventId)}>
              {event.eventName}
            </SelectItem>
          ))}
          </SelectContent>
        </Select>
      </div>
      <div className="flex items-end">
        <Button type="submit" disabled={saving || !customerId || !onboardingEventId}>
          <ClipboardCheck className="h-4 w-4" />
          {saving ? "Adding" : "Onboard"}
        </Button>
      </div>
    </form>
  );
}
