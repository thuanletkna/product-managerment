import { PagedResultDto } from '../../../shared/dto';
import { CategoryDto } from './category.dto';
import { ProductVariantDto } from './product-variant.dto';
import { ProductAttributeDto } from './product-attribute.dto';

export interface ProductDto {
  id: string;
  name: string;
  slug: string;
  description: string;
  imageUrl?: string;
  categoryId: string;
  category?: CategoryDto;
  variants?: ProductVariantDto[];
  attributes?: ProductAttributeDto[];
  createdDate: Date | string;
  modifiedDate: Date | string;
}

export interface GetProductRequestInput {
  maxResultCount?: number;
  skipCount?: number;
  sorting?: string;
  filter?: string;
  name?: string;
  slug?: string;
  categoryId?: string;
}

