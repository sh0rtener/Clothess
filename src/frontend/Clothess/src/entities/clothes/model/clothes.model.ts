import { FormControl, FormGroup } from "@angular/forms";
import { environment } from "../../../shared/config/environment";
import { ClothesColor } from "./clothes-color.model";
import { ClothesGender } from "./clothes-gender.model";
import { ClothesImage } from "./clothes-image.model";
import { ClothesSize } from "./clothes-size.model";
import { ClothesType } from "./clothes-type.model";
import { Money } from "./money.model";
import { CurrencyType } from "./currency-type.model";

export interface Clothes {
    id: number;
    name: string;
    description: string;
    color: ClothesColor;
    gender: ClothesGender;
    size: ClothesSize;
    type: ClothesType;
    cost: Money;
    stock: number;
    images: ClothesImage[]
}

export function getImageUrl(img: ClothesImage | undefined) {
    if (img == null) {
        return '/images/about-img.jpg';
    }

    return `${environment.apiUrl}/clothes/image?name=${img.url}`
}

export function createClothesModelForm() {
    return new FormGroup({
        name: new FormControl(''),
        description: new FormControl(''),
        color: new FormControl<ClothesColor>(ClothesColor.Black),
        gender: new FormControl<ClothesGender>(ClothesGender.Unisex),
        size: new FormControl<ClothesSize>(ClothesSize.OneSize),
        type: new FormControl<ClothesType>(ClothesType.TShirt),
        cost: new FormControl<number>(0),
        stock: new FormControl<number>(0),
        images: new FormControl<File | null>(null)
    })
}