import { Save } from "lucide-react";
import { type FormEvent, useState } from "react";
import type { OnboardingEvent, OnboardingEventRequest } from "../../api/onboardingEvents";
import { Button } from "../../components/ui/button";
import { Input } from "../../components/ui/input";
import { Label } from "../../components/ui/label";
import { Textarea } from "../../components/ui/textarea";

type EventFormProps = {
  event?: OnboardingEvent;
  onSubmit: (request: OnboardingEventRequest) => Promise<void>;
  onCancel?: () => void;
};

export function EventForm({ event, onSubmit, onCancel }: EventFormProps) {
  const [eventName, setEventName] = useState(event?.eventName ?? "");
  const [description, setDescription] = useState(event?.description ?? "");
  const [eventDate, setEventDate] = useState(formatDateInput(event?.eventDate));
  const [saving, setSaving] = useState(false);

  async function handleSubmit(formEvent: FormEvent<HTMLFormElement>) {
    formEvent.preventDefault();
    setSaving(true);

    try {
      await onSubmit({
        eventName,
        description: description || undefined,
        eventDate,
      });

      if (!event) {
        setEventName("");
        setDescription("");
        setEventDate("");
      }
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="grid gap-4 p-5 md:grid-cols-[1fr_220px]" onSubmit={handleSubmit}>
      <div className="space-y-2">
        <Label>Event name</Label>
        <Input value={eventName} onChange={(change) => setEventName(change.target.value)} required />
      </div>
      <div className="space-y-2">
        <Label>Event date</Label>
        <Input
          type="date"
          value={eventDate}
          onChange={(change) => setEventDate(change.target.value)}
          required
        />
      </div>
      <div className="space-y-2 md:col-span-2">
        <Label>Description</Label>
        <Textarea value={description} onChange={(change) => setDescription(change.target.value)} />
      </div>
      <div className="flex gap-2 md:col-span-2">
        <Button type="submit" disabled={saving}>
          <Save className="h-4 w-4" />
          {saving ? "Saving" : event ? "Save changes" : "Create event"}
        </Button>
        {onCancel ? (
          <Button type="button" variant="secondary" onClick={onCancel}>
            Cancel
          </Button>
        ) : null}
      </div>
    </form>
  );
}

function formatDateInput(value?: string) {
  if (!value) return "";
  return value.slice(0, 10);
}
