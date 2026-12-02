import { HttpParams } from "@angular/common/http";
import { FormControl, FormControlName, FormGroup } from "@angular/forms";
import { ClothesType } from "../model/clothes-type.model";
import { ClothesColor } from "../model/clothes-color.model";
import { ClothesGender } from "../model/clothes-gender.model";
import { ClothesSize } from "../model/clothes-size.model";

export interface ClothesFilter {
    name?: string | undefined;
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

export function createFilterForm() {
    return new FormGroup({
        name: new FormControl(''),
        color: new FormControl<ClothesColor | null>(null),
        gender: new FormControl<ClothesGender | null>(null),
        size: new FormControl<ClothesSize | null>(null),
        type: new FormControl<ClothesType | null>(null),
        costFrom: new FormControl(''),
        costTo: new FormControl(''),
        showEmpty: new FormControl('false')
    })
}