declare global {
  interface Array<T> {
    sum(selector?: (item: T) => number): number;
    max(selector?: (item: T) => number): number;
    distinct(selector?: (item: T) => any): T[];
    filterIf(condition: any, predicate: (item: T) => boolean): T[];
    orderBy(sorting?: string): T[];
    pagedBy(filter: { skipCount?: number; maxResultCount?: number }): T[];
  }
}

if (!Array.prototype.sum) {
  Array.prototype.sum = function <T>(selector?: (item: T) => number): number {
    if (!selector) {
      return this.reduce((sum, item) => sum + (Number(item) || 0), 0);
    }
    return this.reduce((sum, item) => sum + (selector(item) || 0), 0);
  };
}

if (!Array.prototype.max) {
  Array.prototype.max = function <T>(selector?: (item: T) => number): number {
    if (this.length === 0) return 0;
    if (!selector) {
      return Math.max(...this.map(item => Number(item) || 0));
    }
    return Math.max(...this.map(item => selector(item) || 0));
  };
}

if (!Array.prototype.distinct) {
  Array.prototype.distinct = function <T>(selector?: (item: T) => any): T[] {
    if (!selector) {
      return Array.from(new Set(this));
    }
    const seen = new Set();
    return this.filter(item => {
      const key = selector(item);
      if (seen.has(key)) {
        return false;
      }
      seen.add(key);
      return true;
    });
  };
}

if (!Array.prototype.filterIf) {
  Array.prototype.filterIf = function <T>(condition: any, predicate: (item: T) => boolean): T[] {
    if (!condition) {
      return this;
    }
    return this.filter(predicate);
  };
}

if (!Array.prototype.orderBy) {
  Array.prototype.orderBy = function <T>(sorting?: string): T[] {
    if (!sorting) {
      return [...this];
    }
    const [field, direction] = sorting.trim().split(' ');
    const isDesc = direction?.toLowerCase() === 'desc';
    const sorted = [...this].sort((a, b) => {
      const aVal = this.getNestedValue(a, field);
      const bVal = this.getNestedValue(b, field);
      if (aVal === bVal) return 0;
      const comparison = aVal > bVal ? 1 : -1;
      return isDesc ? -comparison : comparison;
    });
    return sorted;
  };
}

if (!Array.prototype.pagedBy) {
  Array.prototype.pagedBy = function <T>(filter: { skipCount?: number; maxResultCount?: number }): T[] {
    const skip = filter.skipCount || 0;
    const take = filter.maxResultCount || 10;
    return this.slice(skip, skip + take);
  };
}

// Helper function for nested property access
(Array.prototype as any).getNestedValue = function (obj: any, path: string): any {
  return path.split('.').reduce((current, prop) => current?.[prop], obj);
};

export {};

