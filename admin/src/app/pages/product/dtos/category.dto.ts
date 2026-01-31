export interface CategoryDto {
  id: string;
  name: string;
  slug: string;
  parentId?: string;
  parent?: CategoryDto;
  children?: CategoryDto[];
  products?: any[];
  createdDate: Date | string;
  modifiedDate: Date | string;
}

