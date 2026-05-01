import { Pencil } from "lucide-react";
import { useState } from "react";
import {
  createCustomer,
  updateCustomer,
  type CustomerDetails,
  type EditCustomerRequest,
  type NewCustomerRequest,
  useCustomers,
} from "../../api/customers";
import { Badge } from "../../components/ui/badge";
import { Button } from "../../components/ui/button";
import { PageHeader } from "../../components/app/PageHeader";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "../../components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../../components/ui/table";
import { CustomerForm } from "./CustomerForm";

export function CustomersPage() {
  const [editing, setEditing] = useState<CustomerDetails | undefined>();
  const { data: customers = [], error, mutate } = useCustomers();

  async function handleCreate(request: NewCustomerRequest | EditCustomerRequest) {
    await createCustomer(request as NewCustomerRequest);
    await mutate();
  }

  async function handleUpdate(request: NewCustomerRequest | EditCustomerRequest) {
    if (!editing) return;
    await updateCustomer(editing.customerId, request);
    setEditing(undefined);
    await mutate();
  }

  return (
    <>
      <PageHeader
        title="Customers"
        description="Register customers and maintain their contact details for onboarding."
      />
      {error ? <Badge variant="destructive">{(error as Error).message}</Badge> : null}

      <Card>
        <CardHeader>
          <CardTitle>{editing ? "Edit customer" : "Register customer"}</CardTitle>
          <CardDescription>A customer needs at least one contact detail.</CardDescription>
        </CardHeader>
        <CardContent className="p-0">
        <CustomerForm
          key={editing?.customerId ?? "new"}
          customer={editing}
          onSubmit={editing ? handleUpdate : handleCreate}
          onCancel={editing ? () => setEditing(undefined) : undefined}
        />
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Customer directory</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead className="text-center">Name</TableHead>
              <TableHead className="text-center">Contact</TableHead>
              <TableHead className="text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {customers.map((customer) => (
              <TableRow key={customer.customerId}>
                <TableCell className="text-center">
                  <p className="font-medium text-neutral-950">{customer.fullName}</p>
                  {/* <p className="text-xs text-neutral-500">{customer.customerId}</p> */}
                </TableCell>
                <TableCell className="text-center">
                  <p>{customer.email || "---"}</p>
                  <p className="text-xs text-neutral-500">{customer.mobileNumber || "---"}</p>
                </TableCell>
                <TableCell className="text-right">
                  <Button variant="secondary" size="sm" onClick={() => setEditing(customer)}>
                    <Pencil className="h-3.5 w-3.5" />
                    Edit
                  </Button>
                </TableCell>
              </TableRow>
            ))}
            {customers.length === 0 ? (
              <TableRow>
                <TableCell colSpan={3} className="py-8 text-center text-neutral-500">
                  No customers found.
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
