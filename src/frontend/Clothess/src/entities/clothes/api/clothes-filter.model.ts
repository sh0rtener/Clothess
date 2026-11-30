import { HttpParams } from "@angular/common/http";

export interface ClothesFilter {
    name?: string;
    colors?: number[];
    genders?: number[];
    sizes?: number[];
    types?: number[];
    'costFrom.Cost'?: number;
    'costFrom.Currency'?: number;
    'costTo.Cost'?: number;
    'costTo.Currency'?: number;
    limit: number;
    offset: number;
    showEmpty?: boolean;
}

export function toHttpParams(filter: ClothesFilter): HttpParams {
    let params = new HttpParams();

    Object.entries(filter).forEach(([key, value]) => {
        if (value === undefined || value === null) {
            return;
        }

        if (Array.isArray(value)) {
            value.forEach(item => {
                params = params.append(key, item.toString());
            });

            return;
        }

        params = params.set(key, value.toString());
    });

    return params;
}