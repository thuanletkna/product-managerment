import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { CategoryService, GetCategoryRequestInput } from './category.service';
import { CategoryDto } from '../product/dtos/category.dto';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableQueryParams, NzTableSortOrder } from 'ng-zorro-antd/table';

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzButtonModule,
    NzIconModule,
    NzInputModule,
    NzPaginationModule,
    NzSpinModule,
  ],
  templateUrl: './category.component.html',
  styleUrls: ['./category.component.scss']
})
export class CategoryComponent implements OnInit {
  listOfData: CategoryDto[] = [];
  loading = false;
  total = 0;
  pageSize = 10;
  pageIndex = 1;
  searchValue = '';
  sortField: string | null = null;
  sortOrder: NzTableSortOrder = null;
  allCategories: CategoryDto[] = [];
  private isInitialLoad = true;

  constructor(
    private categoryService: CategoryService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.loadAllCategories();
    // Đọc query params từ URL
    this.route.queryParams.subscribe(params => {
      if (params['page']) {
        this.pageIndex = +params['page'];
      }
      if (params['pageSize']) {
        this.pageSize = +params['pageSize'];
      }
      if (params['search']) {
        this.searchValue = params['search'];
      }
      if (params['sortField']) {
        this.sortField = params['sortField'];
      }
      if (params['sortOrder']) {
        this.sortOrder = params['sortOrder'] as NzTableSortOrder;
      }
      
      if (this.isInitialLoad) {
        this.isInitialLoad = false;
        this.loadData(false, true);
      } else {
        this.loadData(false, true);
      }
    });
  }

  loadAllCategories() {
    this.categoryService.getAll().subscribe({
      next: (categories) => {
        this.allCategories = categories;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      },
    });
  }

  getCategoryName(id: string | undefined): string {
    if (!id) return '-';
    const category = this.allCategories.find(c => c.id === id);
    return category?.name || '-';
  }

  loadData(reset: boolean = false, skipUpdateUrl: boolean = false): void {
    if (reset) {
      this.pageIndex = 1;
    }

    // Cập nhật query params lên URL (trừ khi đang đọc từ URL)
    if (!skipUpdateUrl) {
      this.updateQueryParams();
    }

    this.loading = true;
    const params: GetCategoryRequestInput = {
      maxResultCount: this.pageSize,
      skipCount: (this.pageIndex - 1) * this.pageSize,
      sorting: this.sortField && this.sortOrder
        ? `${this.sortField} ${this.sortOrder === 'ascend' ? 'asc' : 'desc'}`
        : undefined,
      filter: this.searchValue || undefined,
    };

    this.categoryService.getByPaged(params).subscribe({
      next: (result) => {
        this.listOfData = result.items;
        this.total = result.totalCount;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.loading = false;
      },
    });
  }

  private updateQueryParams(): void {
    const queryParams: any = {};
    
    if (this.pageIndex > 1) {
      queryParams['page'] = this.pageIndex;
    }
    if (this.pageSize !== 10) {
      queryParams['pageSize'] = this.pageSize;
    }
    if (this.searchValue) {
      queryParams['search'] = this.searchValue;
    }
    if (this.sortField) {
      queryParams['sortField'] = this.sortField;
    }
    if (this.sortOrder) {
      queryParams['sortOrder'] = this.sortOrder;
    }

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: queryParams,
      queryParamsHandling: '',
      replaceUrl: true
    });
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    const { pageSize, pageIndex, sort } = params;
    const currentSort = sort.find(item => item.value !== null);

    this.pageSize = pageSize;
    this.pageIndex = pageIndex;
    this.sortField = currentSort?.key || null;
    this.sortOrder = currentSort?.value || null;

    this.loadData();
  }

  search(): void {
    this.loadData(true);
  }

  reset(): void {
    this.searchValue = '';
    this.loadData(true);
  }

  editCategory(row: CategoryDto): void {
    if (row.id) {
      this.router.navigate(['/category/edit', row.id]);
    }
  }

  deleteCategory(row: CategoryDto): void {
    if (!row.id) return;
    
    if (confirm(`Are you sure you want to delete "${row.name}"?`)) {
      this.categoryService.deleteById(row.id).subscribe({
        next: () => {
          this.loadData();
          this.loadAllCategories();
        },
        error: (error) => {
          console.error('Error deleting category:', error);
        },
      });
    }
  }

  createCategory(): void {
    this.router.navigate(['/category/create']);
  }

  formatDate(date: Date | string | undefined): string {
    if (!date) return '';
    return new Date(date).toLocaleString('en-US');
  }
}

