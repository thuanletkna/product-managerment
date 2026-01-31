import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductService } from '../product.service';
import { ProductDto } from '../dtos/product.dto';
import { CreateProductInput, UpdateProductInput } from '../dtos/product-request-input.dto';
import { CategoryDto } from '../dtos/category.dto';
import { CategoryService } from '../../category/category.service';
import { ProductVariantDto } from '../dtos/product-variant.dto';
import { ProductVariantOptionDto } from '../dtos/product-variant-option.dto';
import { ProductAttributeDto } from '../dtos/product-attribute.dto';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzMessageModule, NzMessageService } from 'ng-zorro-antd/message';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';

@Component({
  selector: 'app-create-update-product',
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
    NzInputNumberModule,
    NzSwitchModule,
    NzTableModule,
    NzDividerModule,
    NzEmptyModule,
    NzIconModule,
  ],
  templateUrl: './create-update-product.component.html',
  styleUrls: ['./create-update-product.component.scss']
})
export class CreateUpdateProductComponent implements OnInit {
  productForm!: FormGroup;
  loading = false;
  loadingCategories = false;
  isEditMode = false;
  productId: string | null = null;
  categories: CategoryDto[] = [];
  imagePreview: string | null = null;

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router,
    private message: NzMessageService
  ) {
    this.initForm();
  }

  ngOnInit() {
    this.productId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.productId;

    this.loadCategories();

    if (this.isEditMode && this.productId) {
      this.loadProduct(this.productId);
    }

    // Watch for image URL changes to show preview
    this.productForm.get('imageUrl')?.valueChanges.subscribe((url) => {
      this.imagePreview = url || null;
    });
  }

  loadCategories() {
    this.loadingCategories = true;
    this.categoryService.getAll().subscribe({
      next: (categories: CategoryDto[]) => {
        this.categories = categories;
        this.loadingCategories = false;
      },
      error: (error: any) => {
        console.error('Error loading categories:', error);
        this.message.error('Failed to load categories');
        this.loadingCategories = false;
      },
    });
  }

  initForm() {
    this.productForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(250)]],
      slug: ['', [Validators.required, Validators.maxLength(250)]],
      description: ['', [Validators.required, Validators.maxLength(500)]],
      imageUrl: ['', [Validators.maxLength(500), this.urlValidator.bind(this)]],
      categoryId: ['', [Validators.required]],
      variants: this.fb.array([]),
      attributes: this.fb.array([]),
    });
  }

  get variantsFormArray(): FormArray {
    return this.productForm.get('variants') as FormArray;
  }

  addVariant(variant?: ProductVariantDto) {
    const variantForm = this.fb.group({
      id: [variant?.id || null],
      sku: [variant?.sku || '', [Validators.required, Validators.maxLength(250)]],
      price: [variant?.price || 0, [Validators.required, Validators.min(0)]],
      quantity: [variant?.inventory?.quantity || 0, [Validators.required, Validators.min(0)]],
      reservedQuantity: [variant?.inventory?.reservedQuantity || 0, [Validators.required, Validators.min(0)]],
      imageUrl: [variant?.imageUrl || '', [Validators.maxLength(500), this.urlValidator.bind(this)]],
      isActive: [variant?.isActive ?? true],
      options: this.fb.array([]),
    });

    // Add options if variant exists
    if (variant?.options && variant.options.length > 0) {
      variant.options.forEach(option => {
        this.addVariantOption(variantForm, option);
      });
    }

    this.variantsFormArray.push(variantForm);
  }

  removeVariant(index: number) {
    this.variantsFormArray.removeAt(index);
  }

  getVariantOptions(variantIndex: number): FormArray {
    return this.variantsFormArray.at(variantIndex).get('options') as FormArray;
  }

  addVariantOption(variantForm: FormGroup | number, option?: ProductVariantOptionDto) {
    let optionsArray: FormArray;
    
    if (typeof variantForm === 'number') {
      // Called from template with variant index
      optionsArray = this.getVariantOptions(variantForm);
    } else {
      // Called from code with FormGroup
      optionsArray = variantForm.get('options') as FormArray;
    }
    
    const optionForm = this.fb.group({
      id: [option?.id || null],
      optionName: [option?.optionName || '', [Validators.required, Validators.maxLength(250)]],
      optionValue: [option?.optionValue || '', [Validators.required, Validators.maxLength(250)]],
    });
    optionsArray.push(optionForm);
  }

  removeVariantOption(variantIndex: number, optionIndex: number) {
    const optionsArray = this.getVariantOptions(variantIndex);
    optionsArray.removeAt(optionIndex);
  }

  get attributesFormArray(): FormArray {
    return this.productForm.get('attributes') as FormArray;
  }

  addAttribute(attribute?: ProductAttributeDto) {
    const attributeForm = this.fb.group({
      id: [attribute?.id || null],
      attributeName: [attribute?.attributeName || '', [Validators.required, Validators.maxLength(250)]],
      attributeValue: [attribute?.attributeValue || '', [Validators.required, Validators.maxLength(250)]],
    });
    this.attributesFormArray.push(attributeForm);
  }

  removeAttribute(index: number) {
    this.attributesFormArray.removeAt(index);
  }

  urlValidator(control: any): { [key: string]: any } | null {
    if (!control.value || control.value.trim() === '') {
      return null; // Don't validate empty values
    }
    try {
      new URL(control.value);
      return null; // Valid URL
    } catch {
      return { invalidUrl: true }; // Invalid URL
    }
  }

  loadProduct(id: string) {
    this.loading = true;
    this.productService.getById(id).subscribe({
      next: (product) => {
        this.productForm.patchValue({
          name: product.name,
          slug: product.slug,
          description: product.description,
          imageUrl: product.imageUrl || '',
          categoryId: product.categoryId,
        });
        this.imagePreview = product.imageUrl || null;

        // Load variants
        if (product.variants && product.variants.length > 0) {
          product.variants.forEach(variant => {
            this.addVariant(variant);
          });
        }

        // Load attributes
        if (product.attributes && product.attributes.length > 0) {
          product.attributes.forEach(attribute => {
            this.addAttribute(attribute);
          });
        }

        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading product:', error);
        const errorMessage = error?.error?.message || 'Failed to load product';
        this.message.error(errorMessage);
        this.loading = false;
        setTimeout(() => {
          this.router.navigate(['/product']);
        }, 2000);
      },
    });
  }

  generateSlug() {
    const name = this.productForm.get('name')?.value;
    if (name) {
      const slug = name
        .toLowerCase()
        .trim()
        .replace(/[^\w\s-]/g, '')
        .replace(/[\s_-]+/g, '-')
        .replace(/^-+|-+$/g, '');
      this.productForm.patchValue({ slug });
    }
  }

  onSubmit() {
    // Validate variants
    let variantsValid = true;
    this.variantsFormArray.controls.forEach((variantControl) => {
      if (variantControl.invalid) {
        variantsValid = false;
        if (variantControl instanceof FormGroup) {
          Object.values(variantControl.controls).forEach((control) => {
            if (control.invalid) {
              control.markAsDirty();
              control.updateValueAndValidity({ onlySelf: true });
            }
          });
        }
      }

      // Validate options
      const optionsArray = variantControl.get('options') as FormArray;
      if (optionsArray) {
        optionsArray.controls.forEach((optionControl) => {
          if (optionControl.invalid) {
            variantsValid = false;
            if (optionControl instanceof FormGroup) {
              Object.values(optionControl.controls).forEach((control) => {
                if (control.invalid) {
                  control.markAsDirty();
                  control.updateValueAndValidity({ onlySelf: true });
                }
              });
            }
          }
        });
      }
    });

    // Validate attributes
    let attributesValid = true;
    this.attributesFormArray.controls.forEach((attributeControl) => {
      if (attributeControl.invalid) {
        attributesValid = false;
        if (attributeControl instanceof FormGroup) {
          Object.values(attributeControl.controls).forEach((control) => {
            if (control.invalid) {
              control.markAsDirty();
              control.updateValueAndValidity({ onlySelf: true });
            }
          });
        }
      }
    });

    if (this.productForm.valid && variantsValid && attributesValid) {
      this.loading = true;
      const formValue = this.productForm.value;
      
      // Clean up empty imageUrl
      if (!formValue.imageUrl || formValue.imageUrl.trim() === '') {
        delete formValue.imageUrl;
      }

      // Process variants
      const variants = formValue.variants.map((variant: any) => {
        const variantData: ProductVariantDto = {
          id: variant.id || undefined,
          sku: variant.sku,
          price: variant.price,
          inventory: {
            quantity: variant.quantity || 0,
            reservedQuantity: variant.reservedQuantity || 0,
          },
          isActive: variant.isActive,
          options: variant.options || [],
        };

        // Clean up empty imageUrl
        if (variant.imageUrl && variant.imageUrl.trim() !== '') {
          variantData.imageUrl = variant.imageUrl;
        }

        // Clean up options - remove empty id
        if (variantData.options) {
          variantData.options = variantData.options.map((opt: any) => ({
            id: opt.id || undefined,
            optionName: opt.optionName,
            optionValue: opt.optionValue,
          }));
        }

        return variantData;
      });

      // Process attributes
      const attributes = formValue.attributes.map((attribute: any) => {
        const attr: any = {
          attributeName: attribute.attributeName,
          attributeValue: attribute.attributeValue,
        };
        if (attribute.id) {
          attr.id = attribute.id;
        }
        return attr;
      });


      const productData = {
        ...formValue,
        variants: variants.length > 0 ? variants : undefined,
        attributes: attributes.length > 0 ? attributes : undefined,
      };

      if (this.isEditMode && this.productId) {
        const updateInput: UpdateProductInput = {
          id: this.productId,
          ...productData,
        };

        this.productService.update(updateInput).subscribe({
          next: () => {
            this.message.success('Product updated successfully');
            setTimeout(() => {
              this.router.navigate(['/product']);
            }, 500);
          },
          error: (error: any) => {
            console.error('Error updating product:', error);
            const errorMessage = error?.error?.message || error?.error?.error?.message || 'Failed to update product';
            this.message.error(errorMessage);
            this.loading = false;
          },
        });
      } else {
        const createInput: CreateProductInput = {
          ...productData,
        };

        this.productService.create(createInput).subscribe({
          next: () => {
            this.message.success('Product created successfully');
            setTimeout(() => {
              this.router.navigate(['/product']);
            }, 500);
          },
          error: (error: any) => {
            console.error('Error creating product:', error);
            const errorMessage = error?.error?.message || error?.error?.error?.message || 'Failed to create product';
            this.message.error(errorMessage);
            this.loading = false;
          },
        });
      }
    } else {
      // Mark all fields as touched to show validation errors
      Object.values(this.productForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.warning('Please fill in all required fields correctly');
    }
  }

  onCancel() {
    this.router.navigate(['/product']);
  }
}

