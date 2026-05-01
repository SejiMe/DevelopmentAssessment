import { Pencil, Trash2 } from "lucide-react";
import { useState } from "react";
import {
  createOnboardingEvent,
  deleteOnboardingEvent,
  updateOnboardingEvent,
  type OnboardingEvent,
  type OnboardingEventRequest,
  useOnboardingEvents,
} from "../../api/onboardingEvents";
import { Badge } from "../../components/ui/badge";
import { Button } from "../../components/ui/button";
import { PageHeader } from "../../components/app/PageHeader";
import { Card, CardContent, CardHeader, CardTitle } from "../../components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../../components/ui/table";
import { EventForm } from "./EventForm";

export function EventsPage() {
  const [editing, setEditing] = useState<OnboardingEvent | undefined>();
  const [commandError, setCommandError] = useState("");
  const { data: events = [], error, mutate } = useOnboardingEvents();

  async function handleCreate(request: OnboardingEventRequest) {
    await createOnboardingEvent(request);
    setCommandError("");
    await mutate();
  }

  async function handleUpdate(request: OnboardingEventRequest) {
    if (!editing) return;
    await updateOnboardingEvent(editing.onboardingEventId, request);
    setEditing(undefined);
    setCommandError("");
    await mutate();
  }

  async function handleDelete(eventId: number) {
    try {
      await deleteOnboardingEvent(eventId);
      setCommandError("");
      await mutate();
    } catch (err) {
      setCommandError((err as Error).message);
    }
  }

  const displayError = commandError || (error as Error | undefined)?.message;

  return (
    <>
      <PageHeader
        title="Onboarding events"
        description="Create and maintain scheduled events. Past dates are rejected by the backend."
      />
      {displayError ? <Badge variant="destructive">{displayError}</Badge> : null}

      <Card>
        <CardHeader>
          <CardTitle>{editing ? "Edit event" : "Create event"}</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
        <EventForm
          key={editing?.onboardingEventId ?? "new"}
          event={editing}
          onSubmit={editing ? handleUpdate : handleCreate}
          onCancel={editing ? () => setEditing(undefined) : undefined}
        />
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Event list</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>Event</TableHead>
              <TableHead>Date</TableHead>
              <TableHead>Description</TableHead>
              <TableHead className="text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {events.map((event) => (
              <TableRow key={event.onboardingEventId}>
                <TableCell className="font-medium text-neutral-950">{event.eventName}</TableCell>
                <TableCell>{new Date(event.eventDate).toLocaleDateString()}</TableCell>
                <TableCell>{event.description || "No description"}</TableCell>
                <TableCell className="text-right">
                  <div className="flex justify-end gap-2">
                    <Button variant="secondary" size="sm" onClick={() => setEditing(event)}>
                      <Pencil className="h-3.5 w-3.5" />
                      Edit
                    </Button>
                    <Button variant="destructive" size="sm" onClick={() => void handleDelete(event.onboardingEventId)}>
                      <Trash2 className="h-3.5 w-3.5" />
                      Delete
                    </Button>
                  </div>
                </TableCell>
              </TableRow>
            ))}
            {events.length === 0 ? (
              <TableRow>
                <TableCell colSpan={4} className="py-8 text-center text-neutral-500">
                  No events found.
                </TableCell>
              </TableRow>
            ) : null}
          </TableBody>
        </Table>
        </CardContent>
      </Card>
    </>
  );
}
