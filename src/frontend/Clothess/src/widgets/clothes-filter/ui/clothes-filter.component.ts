import { Component } from "@angular/core";
import { InputComponent } from "../../../shared/ui/input/input.component";
import { ReactiveFormsModule } from "@angular/forms";
import { PrimaryButtonComponent } from "../../../shared/ui/button/button.component";
import { SelectComponent, SelectOption } from "../../../shared/ui/select/select.component";
import { createFilterForm } from "../../../entities/clothes/api/clothes-filter.model";
import { ClothesType } from "../../../entities/clothes/model/clothes-type.model";
import { ClothesColor } from "../../../entities/clothes/model/clothes-color.model";
import { ClothesGender } from "../../../entities/clothes/model/clothes-gender.model";
import { ClothesSize } from "../../../entities/clothes/model/clothes-size.model";

@Component({
    selector: 'app-clothes-filter',
    templateUrl: './clothes-filter.component.html',
    styleUrl: './clothes-filter.component.scss',
    imports: [InputComponent, ReactiveFormsModule, PrimaryButtonComponent, SelectComponent]
})
export class ClothesFilter {
    clothesFilterForm = createFilterForm();

    showEmptyOptions: SelectOption[] = [
        { label: 'Да', value: 'true' },
        { label: 'Нет', value: 'false' }
    ];

    clothesColorOptions: SelectOption[] = Object.entries(ClothesColor)
        .filter(([key]) => isNaN(Number(key)))
        .map(([key, value]) => ({
            label: key,
            value: value
        }));

    clothesGenderOptions: SelectOption[] = Object.entries(ClothesGender)
        .filter(([key]) => isNaN(Number(key)))
        .map(([key, value]) => ({
            label: key,
            value: value
        }));

    clothesSizeOptions: SelectOption[] = Object.entries(ClothesSize)
        .filter(([key]) => isNaN(Number(key)))
        .map(([key, value]) => ({
            label: key,
            value: value
        }));

    clothesTypeOptions: SelectOption[] = Object.entries(ClothesType)
        .filter(([key]) => isNaN(Number(key)))
        .map(([key, value]) => ({
            label: key,
            value: value
        }));

    onSubmit() {
        console.log(this.clothesFilterForm);
    }

    clear () { this.clothesFilterForm.reset({
        name: '',
        color: null,
        gender: null,
        size: null,
        type: null,
        costFrom: null,
        costTo: null,
        showEmpty: 'false'
    }); }
}