import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useCreateCustomer } from "../hooks/useCustomers";

const schema = z.object({
  fullName: z.string().min(1, "Required").max(200),
  email: z.string().email("Enter a valid email"),
  phone: z.string().max(30).optional(),
  address: z.string().max(500).optional(),
});

type FormValues = z.infer<typeof schema>;

export function CustomerForm({ onCreated }: { onCreated?: () => void }) {
  const createCustomer = useCreateCustomer();
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = handleSubmit((values) => {
    createCustomer.mutate(values, {
      onSuccess: () => {
        reset();
        onCreated?.();
      },
    });
  });

  return (
    <form onSubmit={onSubmit} className="grid grid-cols-2 gap-4 sm:grid-cols-5">
      <div className="space-y-1.5">
        <Label htmlFor="fullName">Full name</Label>
        <Input id="fullName" {...register("fullName")} />
        {errors.fullName && <p className="text-xs text-destructive">{errors.fullName.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="email">Email</Label>
        <Input id="email" type="email" {...register("email")} />
        {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="phone">Phone</Label>
        <Input id="phone" {...register("phone")} />
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="address">Address</Label>
        <Input id="address" {...register("address")} />
      </div>
      {createCustomer.isError && (
        <p className="col-span-2 text-xs text-destructive sm:col-span-5">
          Could not create the customer (duplicate email?).
        </p>
      )}
      <div className="flex items-end">
        <Button type="submit" disabled={createCustomer.isPending}>
          {createCustomer.isPending ? "Adding..." : "Add customer"}
        </Button>
      </div>
    </form>
  );
}
