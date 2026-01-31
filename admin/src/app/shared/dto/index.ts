export interface PagedResultDto<T> {
  items: T[];
  totalCount: number;
}

export enum Status {
  Active = 1,
  Inactive = 0,
}

export interface SelectOptionDto {
  value: any;
  label: string;
}

