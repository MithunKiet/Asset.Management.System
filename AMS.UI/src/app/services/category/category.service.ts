import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { Category } from 'src/app/models/dto/categories/category';
import { CategoryRequestDto } from 'src/app/models/dto/categories/categoryRequestDto';
import { environment } from 'src/environments/environment';
const API_CATEGORY_URL = `${environment.apiBaseUrls.v1}category`;

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  constructor(private http: HttpClient) { }
  fatchCategories(): Observable<ApiResponse<Category[]>> {
    return this.http.get<ApiResponse<Category[]>>(
      API_CATEGORY_URL + '/categories'
    );
  }
  async addCategory(newCategory: CategoryRequestDto): Promise<ApiResponse<CategoryRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<CategoryRequestDto>>(`${API_CATEGORY_URL}/create-update`, newCategory)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<CategoryRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<CategoryRequestDto>>(`${API_CATEGORY_URL}/update-status?id=` + id, {},));
  }

  async delete(id: number): Promise<ApiResponse<CategoryRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<CategoryRequestDto>>(`${API_CATEGORY_URL}/delete?id=` + id));
  }
}
