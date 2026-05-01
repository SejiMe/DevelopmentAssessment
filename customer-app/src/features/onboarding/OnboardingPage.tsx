import { Trash2 } from "lucide-react";
import { useState } from "react";
import { useCustomers } from "../../api/customers";
import {
  deleteOnboardedCustomer,
  onboardCustomer,
  type OnboardCustomerRequest,
  useOnboardedCustomers,
} from "../../api/onboardedCustomers";
import { useOnboardingEvents } from "../../api/onboardingEvents";
import { Badge } from "../../components/ui/badge";
import { Button } from "../../components/ui/button";
import { PageHeader } from "../../components/app/PageHeader";
import { Card, CardContent, CardHeader, CardTitle } from "../../components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../../components/ui/table";
import { OnboardCustomerForm } from "./OnboardCustomerForm";
import { SignatureUpload } from "./SignatureUpload";

export function OnboardingPage() {
  const [commandError, setCommandError] = useState("");
  const customers = useCustomers();
  const events = useOnboardingEvents();
  const onboarded = useOnboardedCustomers();
  const customerList = customers.data ?? [];
  const eventList = events.data ?? [];
  const onboardedCustomers = onboarded.data ?? [];

  async function handleOnboard(request: OnboardCustomerRequest) {
    await onboardCustomer(request);
    setCommandError("");
    await onboarded.mutate();
  }

  async function handleDelete(onboardedCustomerId: string) {
    try {
      await deleteOnboardedCustomer(onboardedCustomerId);
      setCommandError("");
      await onboarded.mutate();
    } catch (err) {
      setCommandError((err as Error).message);
    }
  }

  const queryError = customers.error ?? events.error ?? onboarded.error;
  const displayError = commandError || (queryError as Error | undefined)?.message;

  return (
    <>
      <PageHeader
        title="Onboarding"
        description="Attach registered customers to onboarding events and upload their digital signature image."
      />
      {displayError ? <Badge variant="destructive">{displayError}</Badge> : null}

      <Card>
        <CardHeader>
          <CardTitle>Add customer to event</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
        <OnboardCustomerForm customers={customerList} events={eventList} onSubmit={handleOnboard} />
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Onboarding records</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>Customer</TableHead>
              <TableHead>Event</TableHead>
              <TableHead>Status</TableHead>
              <TableHead>Signature</TableHead>
              <TableHead className="text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {onboardedCustomers.map((item) => (
              <TableRow key={item.onboardedCustomerId}>
                <TableCell className="font-medium text-neutral-950">{item.customerFullName}</TableCell>
                <TableCell>{item.eventName}</TableCell>
                <TableCell>
                  <Badge
                    variant="secondary"
                    className={item.customerHasSigned ? "bg-emerald-50 text-emerald-700" : "bg-amber-50 text-amber-700"}
                  >
                    {item.status}
                  </Badge>
                </TableCell>
                <TableCell>
                  {item.customerHasSigned ? (
                    <Badge variant="secondary" className="bg-emerald-50 text-emerald-700">
                      Signed
                    </Badge>
                  ) : (
                    <SignatureUpload onboardedCustomerId={item.onboardedCustomerId} onUploaded={onboarded.mutate} />
                  )}
                </TableCell>
                <TableCell className="text-right">
                  <Button
                    variant="destructive"
                    size="sm"
                    onClick={() => void handleDelete(item.onboardedCustomerId)}
                  >
                    <Trash2 className="h-3.5 w-3.5" />
                    Delete
                  </Button>
                </TableCell>
              </TableRow>
            ))}
            {onboardedCustomers.length === 0 ? (
              <TableRow>
                <TableCell colSpan={5} className="py-8 text-center text-neutral-500">
                  No onboarding records found.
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
