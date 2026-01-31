export interface CreateCategoryInput {
  name: string;
  slug: string;
  parentId?: string;
}

export interface UpdateCategoryInput {
  id: string;
  name: string;
  slug: string;
  parentId?: string;
}

export type CategoryRequestInput = CreateCategoryInput | UpdateCategoryInput;

