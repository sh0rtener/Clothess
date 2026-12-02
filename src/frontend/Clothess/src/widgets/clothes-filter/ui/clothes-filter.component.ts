import { Component, output } from "@angular/core";
import { InputComponent } from "../../../shared/ui/input/input.component";
import { ReactiveFormsModule } from "@angular/forms";
import { PrimaryButtonComponent } from "../../../shared/ui/button/button.component";
import { SelectComponent, SelectOption } from "../../../shared/ui/select/select.component";
import { ClothesFilter, createFilterForm } from "../../../entities/clothes/api/clothes-filter.model";
import { ClothesType } from "../../../entities/clothes/model/clothes-type.model";
import { ClothesColor } from "../../../entities/clothes/model/clothes-color.model";
import { ClothesGender } from "../../../entities/clothes/model/clothes-gender.model";
import { ClothesSize } from "../../../entities/clothes/model/clothes-size.model";
import { CurrencyType } from "../../../entities/clothes/model/currency-type.model";

@Component({
    selector: 'app-clothes-filter',
    templateUrl: './clothes-filter.component.html',
    styleUrl: './clothes-filter.component.scss',
    imports: [InputComponent, ReactiveFormsModule, PrimaryButtonComponent, SelectComponent]
})
export class ClothesFilterComponent {
    clothesFilterForm = createFilterForm();
    filterChanged = output<ClothesFilter>();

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
        const form = this.clothesFilterForm.getRawValue();

        const filter: ClothesFilter = {
            name: form.name || undefined,

            colors: form.color !== null ? [form.color] : undefined,
            genders: form.gender !== null ? [form.gender] : undefined,
            sizes: form.size !== null ? [form.size] : undefined,
            types: form.type !== null ? [form.type] : undefined,

            'costFrom.Cost': form.costFrom ? Number(form.costFrom) : undefined,
            'costTo.Cost': form.costTo ? Number(form.costTo) : undefined,

            limit: 20,
            offset: 0,

            showEmpty: form.showEmpty === 'true'
        };

        this.filterChanged.emit(filter);
    }

    clear() {
        this.clothesFilterForm.reset({
            name: '',
            color: null,
            gender: null,
            size: null,
            type: null,
            costFrom: null,
            costTo: null,
            showEmpty: 'false'
        });
    }
}