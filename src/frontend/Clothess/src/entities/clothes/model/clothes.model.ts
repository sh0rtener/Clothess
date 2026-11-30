import { ClothesColor } from "./clothes-color.model";
import { ClothesGender } from "./clothes-gender.model";
import { ClothesImage } from "./clothes-image.model";
import { ClothesSize } from "./clothes-size.model";
import { ClothesType } from "./clothes-type.model";
import { Money } from "./money.model";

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