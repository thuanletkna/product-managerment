import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResultDto } from '../../shared/dto';
import { ProductDto, GetProductRequestInput } from './dtos/product.dto';
import { CreateProductInput, UpdateProductInput } from './dtos/product-request-input.dto';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly apiUrl = `${environment.apis.default.url}/api/products`;

  constructor(private http: HttpClient) {}

  /**
   * Get products with pagination
   */
  getByPaged(params: GetProductRequestInput = {}): Observable<PagedResultDto<ProductDto>> {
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
    if (params.categoryId) {
      httpParams = httpParams.set('categoryId', params.categoryId);
    }
    if (params.slug) {
      httpParams = httpParams.set('slug', params.slug);
    }

    return this.http.get<PagedResultDto<ProductDto>>(`${this.apiUrl}/paging`, {
      params: httpParams,
    });
  }

  /**
   * Get product by ID
   */
  getById(id: string): Observable<ProductDto> {
    return this.http.get<ProductDto>(`${this.apiUrl}/${id}`);
  }

  /**
   * Create new product
   */
  create(input: CreateProductInput): Observable<ProductDto> {
    return this.http.post<ProductDto>(`${this.apiUrl}`, input);
  }

  /**
   * Update existing product
   */
  update(input: UpdateProductInput): Observable<ProductDto> {
    return this.http.put<ProductDto>(`${this.apiUrl}/${input.id}`, input);
  }

  /**
   * Save product (create or update)
   */
  save(input: CreateProductInput | UpdateProductInput): Observable<ProductDto> {
    if ('id' in input && input.id) {
      return this.update(input as UpdateProductInput);
    }
    return this.create(input as CreateProductInput);
  }

  /**
   * Delete product by ID
   */
  deleteById(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  /**
   * Delete multiple products
   */
  deleteMany(ids: string[]): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/batch`, {
      body: { ids },
    });
  }
}
