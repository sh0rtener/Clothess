import { Component, model } from "@angular/core";
import { Clothes } from "../../model/clothes.model";

@Component({
    selector: 'app-clothes-card',
    templateUrl: './clothes-card.component.html',
    styleUrl: './clothes-card.component.scss'
})
export class ClothesCardComponent {
    clothes = model.required<Clothes>();
}