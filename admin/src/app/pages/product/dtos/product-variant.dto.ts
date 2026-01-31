import { ProductVariantOptionDto } from './product-variant-option.dto';
import { InventoryDto } from './inventory.dto';

export interface ProductVariantDto {
  id?: string;
  productId?: string;
  sku: string;
  price: number;
  imageUrl?: string;
  isActive: boolean;
  inventory?: InventoryDto;
  options?: ProductVariantOptionDto[];
}

