import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResultDto } from '../../shared/dto';
import { CategoryDto } from '../product/dtos/category.dto';
import { CreateCategoryInput, UpdateCategoryInput } from './dtos/category-request-input.dto';

export interface GetCategoryRequestInput {
  maxResultCount?: number;
  skipCount?: number;
  sorting?: string;
  filter?: string;
  name?: string;
  parentId?: string;
}

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  private readonly apiUrl = `${environment.apis.default.url}/api/categories`;

  constructor(private http: HttpClient) {}

  /**
   * Get categories with pagination
   */
  getByPaged(params: GetCategoryRequestInput = {}): Observable<PagedResultDto<CategoryDto>> {
    let httpParams = new HttpParams();
    
    if (params.maxResultCount) {
      httpParams = httpParams.set('maxResultCount', params.maxResultCount.toString());
    }
    if (params.skipCount) {
      httpParams = httpParams.set('skipCount', params.skipCount.toString());
    }
    if (params.sorting) {
      httpParams = httpParams.set('sorting', params.sorting);
    }
    if (params.filter) {
      httpParams = httpParams.set('filter', params.filter);
    }
    if (params.name) {
      httpParams = httpParams.set('name', params.name);
    }
    if (params.parentId) {
      httpParams = httpParams.set('parentId', params.parentId);
    }

    return this.http.get<PagedResultDto<CategoryDto>>(`${this.apiUrl}/paging`, {
      params: httpParams,
    });
  }

  /**
   * Get all categories (for dropdowns)
   */
  getAll(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${this.apiUrl}`);
  }

  /**
   * Get category by ID
   */
  getById(id: string): Observable<CategoryDto> {
    return this.http.get<CategoryDto>(`${this.apiUrl}/${id}`);
  }

  /**
   * Create new category
   */
  create(input: CreateCategoryInput): Observable<CategoryDto> {
    return this.http.post<CategoryDto>(`${this.apiUrl}`, input);
  }

  /**
   * Update existing category
   */
  update(input: UpdateCategoryInput): Observable<CategoryDto> {
    return this.http.put<CategoryDto>(`${this.apiUrl}/${input.id}`, input);
  }

  /**
   * Delete category by ID
   */
  deleteById(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  /**
   * Delete multiple categories
   */
  deleteMany(ids: string[]): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/batch`, {
      body: { ids },
    });
  }
}

