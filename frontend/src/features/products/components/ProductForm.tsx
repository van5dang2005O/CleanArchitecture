import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useCreateProduct } from "../hooks/useProducts";

const schema = z.object({
  name: z.string().min(1, "Required").max(200),
  sku: z.string().min(1, "Required").max(50),
  description: z.string().max(2000).optional(),
  price: z.coerce.number().min(0),
  currency: z.string().length(3, "3-letter code"),
  stockQuantity: z.coerce.number().int().min(0),
});

type FormValues = z.infer<typeof schema>;

export function ProductForm({ onCreated }: { onCreated?: () => void }) {
  const createProduct = useCreateProduct();
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { currency: "USD", stockQuantity: 0, price: 0 },
  });

  const onSubmit = handleSubmit((values) => {
    createProduct.mutate(values, {
      onSuccess: () => {
        reset({ currency: "USD", stockQuantity: 0, price: 0, name: "", sku: "", description: "" });
        onCreated?.();
      },
    });
  });

  return (
    <form onSubmit={onSubmit} className="grid grid-cols-2 gap-4 sm:grid-cols-6">
      <div className="col-span-2 space-y-1.5">
        <Label htmlFor="name">Name</Label>
        <Input id="name" {...register("name")} />
        {errors.name && <p className="text-xs text-destructive">{errors.name.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="sku">SKU</Label>
        <Input id="sku" {...register("sku")} />
        {errors.sku && <p className="text-xs text-destructive">{errors.sku.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="price">Price</Label>
        <Input id="price" type="number" step="0.01" {...register("price")} />
        {errors.price && <p className="text-xs text-destructive">{errors.price.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="currency">Currency</Label>
        <Input id="currency" {...register("currency")} />
        {errors.currency && <p className="text-xs text-destructive">{errors.currency.message}</p>}
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="stockQuantity">Stock</Label>
        <Input id="stockQuantity" type="number" {...register("stockQuantity")} />
        {errors.stockQuantity && <p className="text-xs text-destructive">{errors.stockQuantity.message}</p>}
      </div>
      {createProduct.isError && (
        <p className="col-span-2 text-xs text-destructive sm:col-span-6">
          Could not create the product (duplicate SKU?).
        </p>
      )}
      <div className="col-span-2 flex items-end sm:col-span-6">
        <Button type="submit" disabled={createProduct.isPending}>
          {createProduct.isPending ? "Adding..." : "Add product"}
        </Button>
      </div>
    </form>
  );
}
