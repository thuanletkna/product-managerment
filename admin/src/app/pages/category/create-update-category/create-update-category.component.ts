import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CategoryService } from '../category.service';
import { CategoryDto } from '../../product/dtos/category.dto';
import { CreateCategoryInput, UpdateCategoryInput } from '../dtos/category-request-input.dto';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzMessageModule, NzMessageService } from 'ng-zorro-antd/message';
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({
  selector: 'app-create-update-category',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzButtonModule,
    NzSelectModule,
    NzCardModule,
    NzSpinModule,
    NzMessageModule,
  ],
  templateUrl: './create-update-category.component.html',
  styleUrls: ['./create-update-category.component.scss']
})
export class CreateUpdateCategoryComponent implements OnInit {
  categoryForm!: FormGroup;
  loading = false;
  isEditMode = false;
  categoryId: string | null = null;
  parentCategories: CategoryDto[] = [];

  constructor(
    private fb: FormBuilder,
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router,
    private message: NzMessageService
  ) {
    this.initForm();
  }

  ngOnInit() {
    this.categoryId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.categoryId;

    this.loadParentCategories();

    if (this.isEditMode && this.categoryId) {
      this.loadCategory(this.categoryId);
    }
  }

  initForm() {
    this.categoryForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(250)]],
      slug: ['', [Validators.required, Validators.maxLength(250)]],
      parentId: [''],
    });
  }

  loadParentCategories() {
    this.categoryService.getAll().subscribe({
      next: (categories) => {
        // Filter out current category if editing to prevent circular reference
        if (this.isEditMode && this.categoryId) {
          this.parentCategories = categories.filter(c => c.id !== this.categoryId);
        } else {
          this.parentCategories = categories;
        }
      },
      error: (error) => {
        console.error('Error loading parent categories:', error);
      },
    });
  }

  loadCategory(id: string) {
    this.loading = true;
    this.categoryService.getById(id).subscribe({
      next: (category) => {
        this.categoryForm.patchValue({
          name: category.name,
          slug: category.slug,
          parentId: category.parentId || '',
        });
        this.loading = false;
        // Reload parent categories after loading category to exclude current one
        this.loadParentCategories();
      },
      error: (error) => {
        console.error('Error loading category:', error);
        this.message.error('Failed to load category');
        this.loading = false;
        this.router.navigate(['/category']);
      },
    });
  }

  generateSlug() {
    const name = this.categoryForm.get('name')?.value;
    if (name) {
      const slug = name
        .toLowerCase()
        .trim()
        .replace(/[^\w\s-]/g, '')
        .replace(/[\s_-]+/g, '-')
        .replace(/^-+|-+$/g, '');
      this.categoryForm.patchValue({ slug });
    }
  }

  onSubmit() {
    if (this.categoryForm.valid) {
      this.loading = true;
      const formValue = this.categoryForm.value;
      
      // Remove parentId if empty
      if (!formValue.parentId) {
        delete formValue.parentId;
      }

      if (this.isEditMode && this.categoryId) {
        const updateInput: UpdateCategoryInput = {
          id: this.categoryId,
          ...formValue,
        };

        this.categoryService.update(updateInput).subscribe({
          next: () => {
            this.message.success('Category updated successfully');
            this.router.navigate(['/category']);
          },
          error: (error) => {
            console.error('Error updating category:', error);
            this.message.error('Failed to update category');
            this.loading = false;
          },
        });
      } else {
        const createInput: CreateCategoryInput = {
          ...formValue,
        };

        this.categoryService.create(createInput).subscribe({
          next: () => {
            this.message.success('Category created successfully');
            this.router.navigate(['/category']);
          },
          error: (error) => {
            console.error('Error creating category:', error);
            this.message.error('Failed to create category');
            this.loading = false;
          },
        });
      }
    } else {
      Object.values(this.categoryForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
    }
  }

  onCancel() {
    this.router.navigate(['/category']);
  }
}

