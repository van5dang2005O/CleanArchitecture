import { zodResolver } from "@hookform/resolvers/zod";
import { useFieldArray, useForm } from "react-hook-form";
import { z } from "zod";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useCustomers } from "@/features/customers/hooks/useCustomers";
import { useProducts } from "@/features/products/hooks/useProducts";
import { useCreateOrder } from "../hooks/useOrders";

const schema = z.object({
  customerId: z.string().min(1, "Select a customer"),
  currency: z.string().length(3, "3-letter code"),
  items: z
    .array(
      z.object({
        productId: z.string().min(1, "Select a product"),
        quantity: z.coerce.number().int().min(1, "Min 1"),
      }),
    )
    .min(1, "Add at least one item"),
});

type FormValues = z.infer<typeof schema>;

const selectClassName =
  "flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm shadow-sm focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring";

export function OrderForm({ onCreated }: { onCreated?: () => void }) {
  const { data: customers } = useCustomers({ pageNumber: 1, pageSize: 100 });
  const { data: products } = useProducts({ pageNumber: 1, pageSize: 100, isActive: true });
  const createOrder = useCreateOrder();

  const {
    register,
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { customerId: "", currency: "USD", items: [{ productId: "", quantity: 1 }] },
  });

  const { fields, append, remove } = useFieldArray({ control, name: "items" });

  const onSubmit = handleSubmit((values) => {
    createOrder.mutate(values, {
      onSuccess: () => {
        reset({ customerId: "", currency: "USD", items: [{ productId: "", quantity: 1 }] });
        onCreated?.();
      },
    });
  });

  return (
    <form onSubmit={onSubmit} className="space-y-4">
      <div className="grid grid-cols-2 gap-4 sm:grid-cols-4">
        <div className="space-y-1.5 sm:col-span-2">
          <Label htmlFor="customerId">Customer</Label>
          <select id="customerId" className={selectClassName} {...register("customerId")}>
            <option value="">Select a customer...</option>
            {customers?.items.map((c) => (
              <option key={c.id} value={c.id}>
                {c.fullName}
              </option>
            ))}
          </select>
          {errors.customerId && <p className="text-xs text-destructive">{errors.customerId.message}</p>}
        </div>
        <div className="space-y-1.5">
          <Label htmlFor="currency">Currency</Label>
          <Input id="currency" {...register("currency")} />
          {errors.currency && <p className="text-xs text-destructive">{errors.currency.message}</p>}
        </div>
      </div>

      <div className="space-y-2">
        <Label>Items</Label>
        {fields.map((field, index) => (
          <div key={field.id} className="grid grid-cols-4 gap-2 sm:grid-cols-6 sm:items-center">
            <div className="col-span-3">
              <select className={selectClassName} {...register(`items.${index}.productId` as const)}>
                <option value="">Select a product...</option>
                {products?.items.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.name} ({p.stockQuantity} in stock)
                  </option>
                ))}
              </select>
              {errors.items?.[index]?.productId && (
                <p className="text-xs text-destructive">{errors.items[index]?.productId?.message}</p>
              )}
            </div>
            <Input type="number" min={1} placeholder="Qty" {...register(`items.${index}.quantity` as const)} />
            <Button
              type="button"
              variant="ghost"
              size="sm"
              onClick={() => remove(index)}
              disabled={fields.length <= 1}
            >
              Remove
            </Button>
          </div>
        ))}
        {errors.items?.message && <p className="text-xs text-destructive">{errors.items.message}</p>}
        <Button type="button" variant="outline" size="sm" onClick={() => append({ productId: "", quantity: 1 })}>
          + Add item
        </Button>
      </div>

      {createOrder.isError && <p className="text-sm text-destructive">Could not create the order (check stock).</p>}
      <Button type="submit" disabled={createOrder.isPending}>
        {createOrder.isPending ? "Placing order..." : "Place order"}
      </Button>
    </form>
  );
}
