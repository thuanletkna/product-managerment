import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class PermissionService {
  getGrantedPolicy(key: string | null | undefined): boolean {
    // Simple implementation - always return true for now
    // Can be enhanced with actual permission checking logic
    if (!key) return true;
    return true;
  }
}

