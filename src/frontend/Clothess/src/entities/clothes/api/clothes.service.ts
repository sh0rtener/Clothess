import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { environment } from "../../../shared/config/environment";
import { ApiResponse } from "../../../shared/api/api-response.model";
import { Clothes } from "../model/clothes.model";
import { ClothesFilter, toHttpParams } from "./clothes-filter.model";

@Injectable({
    providedIn: 'root'
})
export class ClothesApiService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = `${environment.apiUrl}/clothes`;

    getClothesList(filter: ClothesFilter) {
        return this.http.get<ApiResponse<Clothes[]>>(`${this.apiUrl}/all`, { params: toHttpParams(filter) });
    }

    getClothesListCount(filter: ClothesFilter) {
        return this.http.get<ApiResponse<number>>(`${this.apiUrl}/all/count`, { params: toHttpParams(filter) });
    }

    getClothes(id: number) {
        return this.http.get<ApiResponse<Clothes>>(`${this.apiUrl}/` + id);
    }

    createProduct(model: Clothes) {
        return this.http.post<ApiResponse<object>>(`${this.apiUrl}`, model);
    }
}