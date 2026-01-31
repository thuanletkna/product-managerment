import { ProductVariantDto } from './product-variant.dto';
import { ProductAttributeDto } from './product-attribute.dto';

export interface CreateProductInput {
  name: string;
  slug: string;
  description: string;
  imageUrl?: string;
  categoryId: string;
  variants?: ProductVariantDto[];
  attributes?: ProductAttributeDto[];
}

export interface UpdateProductInput {
  id: string;
  name: string;
  slug: string;
  description: string;
  imageUrl?: string;
  categoryId: string;
  variants?: ProductVariantDto[];
  attributes?: ProductAttributeDto[];
}

export type ProductRequestInput = CreateProductInput | UpdateProductInput;

