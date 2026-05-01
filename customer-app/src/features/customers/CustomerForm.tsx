import { Save } from "lucide-react";
import { type FormEvent, type ReactNode, useState } from "react";
import type { CustomerDetails, EditCustomerRequest, NewCustomerRequest } from "../../api/customers";
import { Button } from "../../components/ui/button";
import { Input } from "../../components/ui/input";
import { Label } from "../../components/ui/label";

type CustomerFormProps = {
  customer?: CustomerDetails;
  onSubmit: (request: NewCustomerRequest | EditCustomerRequest) => Promise<void>;
  onCancel?: () => void;
};

export function CustomerForm({ customer, onSubmit, onCancel }: CustomerFormProps) {
  const [firstName, setFirstName] = useState(customer?.firstName ?? "");
  const [lastName, setLastName] = useState(customer?.lastName ?? "");
  const [email, setEmail] = useState(customer?.email ?? "");
  const [mobileNumber, setMobileNumber] = useState(customer?.mobileNumber ?? "");
  const [saving, setSaving] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSaving(true);

    try {
      await onSubmit({
        firstName,
        lastName,
        email: email || undefined,
        mobileNumber: mobileNumber || undefined,
      });

      if (!customer) {
        setFirstName("");
        setLastName("");
        setEmail("");
        setMobileNumber("");
      }
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="grid gap-4 p-5 md:grid-cols-2" onSubmit={handleSubmit}>
      <Field label="First name">
        <Input value={firstName} onChange={(event) => setFirstName(event.target.value)} required />
      </Field>
      <Field label="Last name">
        <Input value={lastName} onChange={(event) => setLastName(event.target.value)} required />
      </Field>
      <Field label="Email">
        <Input type="email" value={email} onChange={(event) => setEmail(event.target.value)} />
      </Field>
      <Field label="Mobile number">
        <Input value={mobileNumber} onChange={(event) => setMobileNumber(event.target.value)} />
      </Field>
      <div className="flex gap-2 md:col-span-2">
        <Button type="submit" disabled={saving}>
          <Save className="h-4 w-4" />
          {saving ? "Saving" : customer ? "Save changes" : "Create customer"}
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

function Field({ label, children }: { label: string; children: ReactNode }) {
  return (
    <div className="space-y-2">
      <Label>{label}</Label>
      {children}
    </div>
  );
}
