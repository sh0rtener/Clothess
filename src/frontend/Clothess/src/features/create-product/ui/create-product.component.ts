import { Component, inject, model, output } from "@angular/core";
import { Clothes, createClothesModelForm } from "../../../entities/clothes/model/clothes.model";
import { ClothesApiService } from "../../../entities/clothes/api/clothes.service";
import { ClothesColor } from "../../../entities/clothes/model/clothes-color.model";
import { ClothesGender } from "../../../entities/clothes/model/clothes-gender.model";
import { ClothesSize } from "../../../entities/clothes/model/clothes-size.model";
import { ClothesType } from "../../../entities/clothes/model/clothes-type.model";
import { CurrencyType } from "../../../entities/clothes/model/currency-type.model";
import { ReactiveFormsModule } from "@angular/forms";
import { InputComponent } from "../../../shared/ui/input/input.component";
import { SelectComponent, SelectOption } from "../../../shared/ui/select/select.component";
import { PrimaryButtonComponent } from "../../../shared/ui/button/button.component";
import { ClothesImage } from "../../../entities/clothes/model/clothes-image.model";
import { ClothesImageService } from "../../../shared/api/clothes-image.service";

@Component({
    selector: 'app-create-product',
    templateUrl: './create-product.component.html',
    styleUrl: './create-product.component.scss',
    imports: [ReactiveFormsModule, InputComponent, SelectComponent, PrimaryButtonComponent]
})
export class CreateProductComponent {
    created = output<Clothes>();
    createProductForm = createClothesModelForm();

    private clothesApiService = inject(ClothesApiService);
    private clothesImageService = inject(ClothesImageService);

    model = model<Clothes>({
        id: 0,
        name: '',
        description: '',
        color: ClothesColor.Black,
        gender: ClothesGender.Unisex,
        size: ClothesSize.OneSize,
        type: ClothesType.TShirt,
        cost: { cost: 0, currency: CurrencyType.Rub },
        stock: 0,
        images: []
    })

    onSubmit() {
        const form = this.createProductForm.value;

        const images: ClothesImage[] = []

        if (form.images != null) {
            const imageGuid = crypto.randomUUID();
            const imageName = 'images/' + imageGuid + form.images.type.replace('image/', '.');

            images.push({ id: crypto.randomUUID(), url: imageName, sortOrdering: 0 })

            this.clothesImageService.upload(form.images, imageName).subscribe(x => console.log('картинка загружена'));
        }

        const clothes: Clothes = {
            id: 0,
            name: form.name || "",
            description: form.description || "",
            color: form.color || ClothesColor.Black,
            gender: form.gender || ClothesGender.Unisex,
            size: form.size || ClothesSize.OneSize,
            type: form.type || ClothesType.TShirt,
            cost: { cost: form.cost || 0, currency: CurrencyType.Rub },
            stock: form.stock || 0,
            images: images
        }

        this.clothesApiService.createProduct(clothes).subscribe(x => console.log('товар успешно добавлен'))
    }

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
}